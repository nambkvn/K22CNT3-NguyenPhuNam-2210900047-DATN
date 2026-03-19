using System.ComponentModel.DataAnnotations;

namespace K22CNT3_NguyễnPhúNam_2210900047_DATN.Models.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập email hoặc tên đăng nhập")]
        public string EmailOrUsername { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập mật khẩu")]
        [DataType(DataType.Password)]
        public string MatKhau { get; set; }

        public bool GhiNhoDangNhap { get; set; }

    }
}
