using Microsoft.EntityFrameworkCore;
using TeamTrackr.Model;
using System;


namespace TeamTrackr.Data
{
    public class TeamTrackrContext(DbContextOptions<TeamTrackrContext> options) : DbContext(options)
    {

        public DbSet<TaskItem> TaskItems { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //seed some data
            modelBuilder.Entity<TaskItem>().HasData(
                new TaskItem
                {
                    Id = 1,
                    Title = "Sample Task",
                    Description = "This is a sample task.",
                    DateCreated = new DateTime(2025, 7, 27),
                    AssignedTo = "User1",
                    Status = TeamTrackr.Model.Enum.TaskItemStatus.NotStarted
                }
            );
        }
    }
}
