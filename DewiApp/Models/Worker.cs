using DewiApp.Models.Common;

namespace DewiApp.Models
{
    public class Worker:BaseEntity
    {
        public string Image {  get; set; }
        public string FullName { get; set; }
        public string Designation {  get; set; }
    }
}
