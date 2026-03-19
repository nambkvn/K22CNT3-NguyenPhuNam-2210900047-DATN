using System.ComponentModel.DataAnnotations;

namespace K22CNT3_NguyễnPhúNam_2210900047_DATN.Models.ViewModels
{
    public class SanPhamViewModel
    {
        public long Id { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn danh mục")]
        public long IdDanhMuc { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tiêu đề")]
        [StringLength(300, ErrorMessage = "Tiêu đề không quá 300 ký tự")]
        public string TieuDe { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập mô tả")]
        public string MoTa { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập giá")]
        [Range(0, double.MaxValue, ErrorMessage = "Giá phải lớn hơn 0")]
        public decimal Gia { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn tình trạng")]
        public string TinhTrang { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn tỉnh/thành")]
        public string TinhThanh { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn quận/huyện")]
        public string QuanHuyen { get; set; }

        // Upload ảnh (tối đa 10)
        [Required(ErrorMessage = "Vui lòng chọn ít nhất 1 ảnh")]
        public List<IFormFile> HinhAnh { get; set; }

        // Thuộc tính sản phẩm (key-value pairs)
        public Dictionary<string, string> ThuocTinh { get; set; }
    }
}
