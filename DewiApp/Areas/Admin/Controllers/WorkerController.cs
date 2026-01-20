using DewiApp.Areas.Admin.ViewModels.Worker;
using DewiApp.DAL.Contexts;
using DewiApp.Models;
using DewiApp.Utilities.Enums;
using DewiApp.Utilities.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace DewiApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class WorkerController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public WorkerController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            List<GetWorkerVM> workerVms = await _context.Workers.Select(w => new GetWorkerVM
            {
                Id = w.Id,
                FullName = w.FullName,
                Designation = w.Designation,
                Image = w.Image
            }).ToListAsync();

            return View(workerVms);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]

        public async Task<IActionResult> Create(CreateWorkerVM createWorkerVM)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }
            if (!createWorkerVM.Photo.ValidateType("image/"))
            {
                ModelState.AddModelError("Photo", "must be an image");
                return View();
            }
            if (createWorkerVM.Photo.ValidateSize(FileSize.MB, 2))
            {
                ModelState.AddModelError("Photo", "Must be less than 2 MB");
                return View();
            }

            Worker worker = new Worker()
            {
                FullName = createWorkerVM.FullName,
                Designation = createWorkerVM.Designation,
                Image = await createWorkerVM.Photo.CreateFile(_env.WebRootPath, "assets", "img", "team")
            };

            await _context.Workers.AddAsync(worker);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(int id)
        {
            if(id==null || id < 1)
            {
                return BadRequest();
            }
            Worker worker = await _context.Workers.FirstOrDefaultAsync(w=>w.Id==id);
            if(worker==null)
            {
                return NotFound();
            }
            UpdateWorkerVM updateWorkerVM = new UpdateWorkerVM()
            {
                FullName = worker.FullName,
                Designation = worker.Designation,
                Image = worker.Image
            };
            return View(updateWorkerVM);
        }

        [HttpPost]
        public async Task<IActionResult> Update(int id, UpdateWorkerVM updateWorkerVM)
        {
            if (id == null || id < 1)
            {
                return BadRequest();
            }
            Worker worker = await _context.Workers.FirstOrDefaultAsync(w => w.Id == id);
            if (worker == null)
            {
                return NotFound();
            }
            if (!ModelState.IsValid)
            {
                return View(updateWorkerVM);
            }
            if(updateWorkerVM.Photo != null)
            {
                if (!updateWorkerVM.Photo.ValidateType("image/"))
                {
                    ModelState.AddModelError("Photo", "must be an image");
                    return View(updateWorkerVM);
                }
                if (updateWorkerVM.Photo.ValidateSize(FileSize.MB, 2))
                {
                    ModelState.AddModelError("Photo", "Must be less than 2 MB");
                    return View(updateWorkerVM);
                }
                string filename = await updateWorkerVM.Photo.CreateFile(_env.WebRootPath, "assets", "img", "team");
                worker.Image.DeleteFile(_env.WebRootPath, "assets", "img", "team");
                worker.Image = filename;
            }

            worker.FullName = updateWorkerVM.FullName;
            worker.Designation = updateWorkerVM.Designation;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            if (id == null || id < 1)
            {
                return BadRequest();
            }
            Worker worker = await _context.Workers.FirstOrDefaultAsync(w => w.Id == id);
            if (worker == null)
            {
                return NotFound();
            }
            worker.Image.DeleteFile(_env.WebRootPath, "assets", "img", "team");
            _context.Workers.Remove(worker);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
