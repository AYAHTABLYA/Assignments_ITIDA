namespace Task1.Models
{
    public class PaginationParam
    {
        private const int MaxPageSize =100;
        private int _PageSize=1;
        private int _page = 1;
        public int page
        {
            get => _page;
            set => _page = value < 1 ? 1 : value;
        }
        public int PageSize
        {
            get {  return _PageSize; }
            set { _PageSize = value > MaxPageSize  ? MaxPageSize : value;  }


        }


    }
}
