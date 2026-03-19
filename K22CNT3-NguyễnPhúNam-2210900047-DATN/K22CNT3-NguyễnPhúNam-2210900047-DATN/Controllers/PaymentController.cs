using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using System.Text;

namespace K22CNT3_NguyễnPhúNam_2210900047_DATN.Controllers
{
    public class PaymentController : Controller
    {
        private readonly IConfiguration _configuration;

        public PaymentController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // VNPay Payment
        public IActionResult CreateVNPayPayment(long orderId, decimal amount)
        {
            var vnpay = new VnPayLibrary();

            vnpay.AddRequestData("vnp_Version", "2.1.0");
            vnpay.AddRequestData("vnp_Command", "pay");
            vnpay.AddRequestData("vnp_TmnCode", _configuration["VNPay:TmnCode"]);
            vnpay.AddRequestData("vnp_Amount", ((long)(amount * 100)).ToString());
            vnpay.AddRequestData("vnp_CreateDate", DateTime.Now.ToString("yyyyMMddHHmmss"));
            vnpay.AddRequestData("vnp_CurrCode", "VND");
            vnpay.AddRequestData("vnp_IpAddr", GetIpAddress());
            vnpay.AddRequestData("vnp_Locale", "vn");
            vnpay.AddRequestData("vnp_OrderInfo", $"Thanh toan don hang {orderId}");
            vnpay.AddRequestData("vnp_OrderType", "other");
            vnpay.AddRequestData("vnp_ReturnUrl", _configuration["VNPay:ReturnUrl"]);
            vnpay.AddRequestData("vnp_TxnRef", orderId.ToString());

            var paymentUrl = vnpay.CreateRequestUrl("https://sandbox.vnpayment.vn/paymentv2/vpcpay.html",
                _configuration["VNPay:HashSecret"]);

            return Redirect(paymentUrl);
        }

        public IActionResult VNPayReturn()
        {
            var vnpay = new VnPayLibrary();

            foreach (var key in Request.Query.Keys)
            {
                if (!string.IsNullOrEmpty(key) && key.StartsWith("vnp_"))
                {
                    vnpay.AddResponseData(key, Request.Query[key]);
                }
            }

            var orderId = long.Parse(vnpay.GetResponseData("vnp_TxnRef"));
            var vnpayTranId = long.Parse(vnpay.GetResponseData("vnp_TransactionNo"));
            var vnpSecureHash = Request.Query["vnp_SecureHash"];
            var responseCode = vnpay.GetResponseData("vnp_ResponseCode");

            bool checkSignature = vnpay.ValidateSignature(vnpSecureHash, _configuration["VNPay:HashSecret"]);

            if (checkSignature)
            {
                if (responseCode == "00")
                {
                    // Payment success
                    TempData["SuccessMessage"] = "Thanh toán thành công!";
                    return RedirectToAction("OrderSuccess", "Orders", new { id = orderId });
                }
                else
                {
                    // Payment failed
                    TempData["ErrorMessage"] = "Thanh toán thất bại!";
                    return RedirectToAction("OrderFailed", "Orders", new { id = orderId });
                }
            }
            else
            {
                TempData["ErrorMessage"] = "Chữ ký không hợp lệ!";
                return RedirectToAction("Index", "Home");
            }
        }

        // MoMo Payment
        public IActionResult CreateMoMoPayment(long orderId, decimal amount)
        {
            var endpoint = "https://test-payment.momo.vn/v2/gateway/api/create";
            var partnerCode = _configuration["MoMo:PartnerCode"];
            var accessKey = _configuration["MoMo:AccessKey"];
            var secretKey = _configuration["MoMo:SecretKey"];
            var orderInfo = $"Thanh toán đơn hàng {orderId}";
            var redirectUrl = _configuration["MoMo:ReturnUrl"];
            var ipnUrl = _configuration["MoMo:IpnUrl"];
            var requestType = "captureWallet";
            var requestId = Guid.NewGuid().ToString();
            var extraData = "";

            var rawHash = $"accessKey={accessKey}&amount={amount}&extraData={extraData}&ipnUrl={ipnUrl}&orderId={orderId}&orderInfo={orderInfo}&partnerCode={partnerCode}&redirectUrl={redirectUrl}&requestId={requestId}&requestType={requestType}";
            var signature = ComputeHmacSha256(rawHash, secretKey);

            var requestData = new
            {
                partnerCode,
                accessKey,
                requestId,
                amount = amount.ToString(),
                orderId = orderId.ToString(),
                orderInfo,
                redirectUrl,
                ipnUrl,
                extraData,
                requestType,
                signature,
                lang = "vi"
            };

            // TODO: Send HTTP POST to MoMo endpoint and redirect
            return RedirectToAction("Index", "Home");
        }

        public IActionResult MoMoReturn()
        {
            var orderId = Request.Query["orderId"];
            var resultCode = Request.Query["resultCode"];

            if (resultCode == "0")
            {
                TempData["SuccessMessage"] = "Thanh toán MoMo thành công!";
                return RedirectToAction("OrderSuccess", "Orders", new { id = orderId });
            }
            else
            {
                TempData["ErrorMessage"] = "Thanh toán MoMo thất bại!";
                return RedirectToAction("OrderFailed", "Orders", new { id = orderId });
            }
        }

        private string GetIpAddress()
        {
            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
            return ipAddress ?? "127.0.0.1";
        }

        private string ComputeHmacSha256(string message, string secret)
        {
            var keyBytes = Encoding.UTF8.GetBytes(secret);
            var messageBytes = Encoding.UTF8.GetBytes(message);

            using (var hmac = new HMACSHA256(keyBytes))
            {
                var hashBytes = hmac.ComputeHash(messageBytes);
                return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
            }
        }
    }

    // VNPay Helper Class
    public class VnPayLibrary
    {
        private SortedList<string, string> _requestData = new SortedList<string, string>();
        private SortedList<string, string> _responseData = new SortedList<string, string>();

        public void AddRequestData(string key, string value)
        {
            if (!string.IsNullOrEmpty(value))
            {
                _requestData.Add(key, value);
            }
        }

        public void AddResponseData(string key, string value)
        {
            if (!string.IsNullOrEmpty(value))
            {
                _responseData.Add(key, value);
            }
        }

        public string GetResponseData(string key)
        {
            return _responseData.ContainsKey(key) ? _responseData[key] : string.Empty;
        }

        public string CreateRequestUrl(string baseUrl, string vnpHashSecret)
        {
            var data = new StringBuilder();

            foreach (var kv in _requestData)
            {
                if (!string.IsNullOrEmpty(kv.Value))
                {
                    data.Append(Uri.EscapeDataString(kv.Key) + "=" + Uri.EscapeDataString(kv.Value) + "&");
                }
            }

            var queryString = data.ToString().TrimEnd('&');
            var signData = queryString;
            var vnpSecureHash = HmacSHA512(vnpHashSecret, signData);

            return $"{baseUrl}?{queryString}&vnp_SecureHash={vnpSecureHash}";
        }

        public bool ValidateSignature(string inputHash, string secretKey)
        {
            var rspRaw = GetResponseData();
            var myChecksum = HmacSHA512(secretKey, rspRaw);
            return myChecksum.Equals(inputHash, StringComparison.InvariantCultureIgnoreCase);
        }

        private string HmacSHA512(string key, string inputData)
        {
            var hash = new StringBuilder();
            var keyBytes = Encoding.UTF8.GetBytes(key);
            var inputBytes = Encoding.UTF8.GetBytes(inputData);

            using (var hmac = new HMACSHA512(keyBytes))
            {
                var hashValue = hmac.ComputeHash(inputBytes);
                foreach (var b in hashValue)
                {
                    hash.Append(b.ToString("x2"));
                }
            }

            return hash.ToString();
        }

        private string GetResponseData()
        {
            var data = new StringBuilder();
            if (_responseData.ContainsKey("vnp_SecureHashType"))
            {
                _responseData.Remove("vnp_SecureHashType");
            }
            if (_responseData.ContainsKey("vnp_SecureHash"))
            {
                _responseData.Remove("vnp_SecureHash");
            }

            foreach (var kv in _responseData)
            {
                if (!string.IsNullOrEmpty(kv.Value))
                {
                    data.Append(kv.Key + "=" + kv.Value + "&");
                }
            }

            return data.ToString().TrimEnd('&');
        }
    }
}
