namespace DewiApp.Areas.Admin.ViewModels.Worker
{
    public class UpdateWorkerVM
    {
        public string Image {  get; set; }
        public IFormFile? Photo { get; set; }
        public string FullName { get; set; }
        public string Designation { get; set; }
    }
}
