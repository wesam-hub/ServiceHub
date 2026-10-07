using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ServiceHub.Domain.Entities;
using ServiceHub.Infrastructure.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceHub.Infrastructure.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(
           DbContextOptions<ApplicationDbContext> options)
           : base(options)
        {
        }


        public DbSet<RequestType> RequestTypes { get; set; }

        public DbSet<RequestStatus> RequestStatuses { get; set; }

        public DbSet<ServiceRequest> ServiceRequests { get; set; }

        public DbSet<RequestHistory> RequestHistories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<RequestStatus>().HasData(
                new RequestStatus
                {
                    Id = 1,
                    Name = "Draft"
                },
                new RequestStatus
                {
                    Id = 2,
                    Name = "Submitted"
                },
                new RequestStatus
                {
                    Id = 3,
                    Name = "Approved"
                },
                new RequestStatus
                {
                    Id = 4,
                    Name = "Assigned"
                },
                new RequestStatus
                {
                    Id = 5,
                    Name = "In Progress"
                },
                new RequestStatus
                {
                    Id = 6,
                    Name = "Completed"
                },
                new RequestStatus
                {
                    Id = 7,
                    Name = "Rejected"
                }
            );
        }

    }
}
