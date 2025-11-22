using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace ToDoApp.Data
{
    public class ToDoListDbContext : DbContext
    {
        #region Sigleton Implementation

        private static readonly object _lock = new();

        private static ToDoListDbContext? _instance;

        private ToDoListDbContext(DbContextOptions<ToDoListDbContext> options)
            : base(options)
        {
        }
        public static void Initialize(string connectionString)
        {
            if (_instance != null) return;
            lock (_lock)
            {
                if (_instance == null)
                {
                    var optionsBuilder = new DbContextOptionsBuilder<ToDoListDbContext>();
                    optionsBuilder.UseSqlServer(connectionString);

                    _instance = new ToDoListDbContext(optionsBuilder.Options);
                }
            }
        }
        public static ToDoListDbContext Instance
        {
            get
            {
                if (_instance == null)
                    throw new InvalidOperationException("ToDoListDbContext not initialized. Call ToDoListDbContext.Initialize(options) before accessing Instance.");
                return _instance;
            }
        }
        #endregion

        public DbSet<ToDoTask> Tasks { get; set; }

        //Tasks Methods
        #region Tasks Methods

        public List<ToDoTask> GetAllTasks()
        {
            return Tasks.ToList();
        }

        public ToDoTask? GetTaskByID(int id)
        {
            return Tasks.FirstOrDefault(t => t.ID == id);
        }

        public void AddTask(ToDoTask task)
        {
            Tasks.Add(task);
            SaveChanges();
        }

        public void AddTask(string title, string description)
        {
            ToDoTask newTask = new ToDoTask()
            {
                Title = title,
                Description = description,
                IsDone = false,
            };
            AddTask(newTask);
        }

        public void UpdateTask(ToDoTask task)
        {
            Tasks.Update(task);
            SaveChanges();
        }
        public void DeleteTask(int id)
        {
            var task = GetTaskByID(id);
            if (task != null)
            {
                Tasks.Remove(task);
                SaveChanges();
            }
        }

        #endregion
    }
}
