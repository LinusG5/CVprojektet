using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using CvSite.Data.Models;


namespace CvSite.Data
{
    public class CvSiteDbContext: IdentityDbContext<User>
    {
        public CvSiteDbContext(DbContextOptions<CvSiteDbContext> options) : base(options) { }

        public DbSet<Competence> Competences { get; set; }
        public DbSet<Education> Educations { get; set; }
        public DbSet<Experience> Experiences { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<UserProject> UserProjects { get; set; }
        public DbSet<Message> Messages { get; set; }
    }
}
