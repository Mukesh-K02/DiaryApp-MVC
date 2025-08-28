using System.ComponentModel;
using DiaryApp.Data;
using DiaryApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace DiaryApp.Controllers
{
	public class DiaryEntriesController : Controller
	{
		private readonly ApplicationDbContext _db;

		public DiaryEntriesController(ApplicationDbContext db)
		{
			_db = db;
		}
		public IActionResult Index()
		{
			List<DiaryEntry> objDiaryEntryList = _db.DiaryEntries.ToList();

			//passing the object to view
			return View(objDiaryEntryList);
		}

		public IActionResult Create()
		{
			return View();
		}

		[HttpPost]
		public IActionResult Create(DiaryEntry diaryEntry)
		{
			//validating the data and adding a error to the particular field
			if (diaryEntry != null && diaryEntry.Title.Length < 3 && diaryEntry.Title.Length > 100)
			{
				ModelState.AddModelError("Title", "Title too short");
			}

			//the data would added only if the model state is valid
			if (ModelState.IsValid)
			{
				_db.DiaryEntries.Add(diaryEntry);
				_db.SaveChanges();
				return RedirectToAction("Index");
			}

			//returns the same page view with error message
			return View(diaryEntry);			
		}

		public IActionResult Edit(int? id)
		{
			if (id == null || id == 0)
			{
				return NotFound();
			}

			DiaryEntry? diaryEntry = _db.DiaryEntries.Find(id);

			if (diaryEntry == null)
			{
				return NotFound();
			}

			return View(diaryEntry);
		}

		[HttpPost]
		public IActionResult Edit(DiaryEntry diaryEntry)
		{
			//validating the data and adding a error to the particular field
			if (diaryEntry != null && diaryEntry.Title.Length < 3 && diaryEntry.Title.Length > 100)
			{
				ModelState.AddModelError("Title", "Title too short");
			}

			//the data would added only if the model state is valid
			if (ModelState.IsValid)
			{
				_db.DiaryEntries.Update(diaryEntry);
				_db.SaveChanges();
				return RedirectToAction("Index");
			}

			//returns the same page view with error message
			return View(diaryEntry);
		}

		public IActionResult Delete(int? id)
		{
			if (id == null || id == 0)
			{
				return NotFound();
			}

			DiaryEntry? diaryEntry = _db.DiaryEntries.Find(id);

			if (diaryEntry == null)
			{
				return NotFound();
			}

			return View(diaryEntry);
		}

		[HttpPost]
		public IActionResult Delete(DiaryEntry obj)
		{
			_db.DiaryEntries.Remove(obj);
			_db.SaveChanges();

			return RedirectToAction("Index");
		}
	}
}
