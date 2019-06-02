using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DicModels
{
    public class TextLabel
    {

        public const string TuVung = "Từ vựng";
        public const string TuCuaToi = "Từ của tôi";
        public const string ThemTuVung = "Thêm từ vựng";
        public const string Sua = "Sửa";
        public const string DanhSachTuVung = "Danh sách từ vựng";
        public const string YNghia = "Ý nghĩa";
        public const string VuiLongNhap = "Vui lòng nhập {0}";
        public const string VeTrangChu = "Trang chủ";
        public const string KhongHienChoNguoiKhac = "Không hiển thị cho người khác";

        public const string TuTimKiem = "Từ tìm kiếm";
        public const string TimKiem = "Tìm kiếm";
        public const string CachViet = "Cách viết";
        public const string LichSuTimKiem = "Lịch sử";

        public const string SendResult = "Nộp bài";
        public const string Luu = "Lưu";
        public const string Thoat = "Thoát";
        public const string LogoCaption = "DicZ";
        public const string SearchPlaceholder = "日本語、nihongo.";

        public const string QuestionTestList = "Luyện tập";
        public const string Chapter = "Chương";

        public const string ImportFile = "Import Files";
        public const string ImportQuestion = "Import câu hỏi";
        public const string ChooseFile = "Chọn file";
        public const string RemoveFile = "Xóa file";

        # region import question column name.
        public const string Row = "dòng";
        public const string level = "level";
        public const string chapter = "chapter";
        public const string part = "part";
        public const string part_description = "part_description";
        public const string question = "question";
        public const string question_description = "question_description";
        public const string option_A = "option_A";
        public const string option_B = "option_B";
        public const string option_C = "option_C";
        public const string option_D = "option_D";
        public const string answer = "answer";
        #endregion

    }

    public class ErrorMsg
    {
        public const string VuiLongNhap = "Vui lòng nhập {0}";
        public const string NhapItHonKyTu = "Vui lòng nhập ít hơn {0} ký tự";
        public const string XinLoi = "Đã xảy ra lỗi. Xin lỗi vì sự bất tiện này.";
        public const string ERROR = "ERROR";

        public const string IsNotAjaxRequest = "Định dạng nội dung yêu cầu không hợp lệ.";

        public const string PleaseChooseExcelFile = "Vui lòng chọn excel file.";
        public const string FileIsEmpty = "File được chọn không chứa dữ liệu.";
    }

    public class ResponseStatus
    {
        public const string OK = "ok";
        public const string ERROR = "error";
        public const string NOTFOUND = "not found";
        public const string INVALID = "invalid";
    }

    public class SessionName
    {
        public const string WordsList = "WordsList";
    }

    public class CookieName{
        public const string HISTORY_SEARCH_ONLINE = "HISTORY_SEARCH_ONLINE";
    }
}