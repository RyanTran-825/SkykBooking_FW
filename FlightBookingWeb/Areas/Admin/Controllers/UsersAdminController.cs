using FlightBookingWeb.Models;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using System.Data.Entity; 
using System.Linq;
using System.Net; 
using System.Web; 
using System.Web.Mvc;
using System.Collections.Generic; 

namespace FlightBookingWeb.Areas.Admin.Controllers
{
    [Authorize(Roles = "SuperAdmin, Admin")]
    public class UsersAdminController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        private UserManager<ApplicationUser> userManager;
        private RoleManager<IdentityRole> roleManager;

        public UsersAdminController()
        {
            var userStore = new UserStore<ApplicationUser>(db);
            userManager = new UserManager<ApplicationUser>(userStore);

            var roleStore = new RoleStore<IdentityRole>(db);
            roleManager = new RoleManager<IdentityRole>(roleStore);
        }

        // GET: Admin/UsersAdmin
        public ActionResult Index()
        {
            var users = db.Users.ToList();
            var roles = db.Roles.ToList();

            var model = new List<UserViewModel>();

            foreach (var user in users)
            {
                var roleId = user.Roles.FirstOrDefault()?.RoleId;
                var roleName = roles.FirstOrDefault(r => r.Id == roleId)?.Name ?? "User";

                model.Add(new UserViewModel
                {
                    Id = user.Id,
                    Email = user.Email,
                    UserName = user.UserName, 
                    RoleName = roleName
                });
            }

            return View(model);
        }

        // GET: Admin/UsersAdmin/Edit/5
        public ActionResult Edit(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var user = db.Users.Find(id);
            if (user == null)
            {
                return HttpNotFound();
            }

            var userToManage = user; 
            if (userManager.IsInRole(userToManage.Id, "SuperAdmin"))
            {
                if (!User.IsInRole("SuperAdmin"))
                {
                    return new HttpStatusCodeResult(HttpStatusCode.Forbidden, "Ban khong co quyen sua tai khoan cua Admin Boss.");
                }
            }

            var userRole = userManager.GetRoles(user.Id).FirstOrDefault();

            var roleList = db.Roles.ToList();

            if (!User.IsInRole("SuperAdmin"))
            {
                roleList.RemoveAll(r => r.Name == "SuperAdmin");
            }

            ViewBag.RoleName = new SelectList(roleList, "Name", "Name", userRole);

            return View(user);
        }

        // POST: Admin/UsersAdmin/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(string id, string RoleName) 
        {
            var user = db.Users.Find(id);
            if (user == null)
            {
                return HttpNotFound();
            }

            var userToManage = user;
            if (userManager.IsInRole(userToManage.Id, "SuperAdmin"))
            {
                if (!User.IsInRole("SuperAdmin"))
                {
                    return new HttpStatusCodeResult(HttpStatusCode.Forbidden, "Ban khong co quyen sua tai khoan cua Admin Boss.");
                }
            }
            var oldRoles = userManager.GetRoles(user.Id);
            userManager.RemoveFromRoles(user.Id, oldRoles.ToArray());
            userManager.AddToRole(user.Id, RoleName);

            return RedirectToAction("Index");
        }

        // GET: Admin/UsersAdmin/Delete/5
        public ActionResult Delete(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var user = db.Users.Find(id);
            if (user == null)
            {
                return HttpNotFound();
            }

            var userToManage = user;
            if (userManager.IsInRole(userToManage.Id, "SuperAdmin"))
            {
                if (!User.IsInRole("SuperAdmin"))
                {
                    return new HttpStatusCodeResult(HttpStatusCode.Forbidden, "Ban khong co quyen sua tai khoan cua Admin Boss.");
                }
            }
            var roleId = user.Roles.FirstOrDefault()?.RoleId;
            var roleName = db.Roles.FirstOrDefault(r => r.Id == roleId)?.Name ?? "User";
            ViewBag.RoleName = roleName;
            return View(user);
        }

        // POST: Admin/UsersAdmin/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(string id)
        {
            var user = db.Users.Find(id);
            var userToManage = user;
            if (userManager.IsInRole(userToManage.Id, "SuperAdmin"))
            {
                if (!User.IsInRole("SuperAdmin"))
                {
                    return new HttpStatusCodeResult(HttpStatusCode.Forbidden, "Ban khong co quyen sua tai khoan cua Admin Boss.");
                }
            }
            db.Users.Remove(user);
            db.SaveChanges();
            return RedirectToAction("Index");
        }


        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}