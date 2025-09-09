using Microsoft.EntityFrameworkCore;

namespace Internship.Repositories
{
    /// <summary>
    /// インターンシップDBコンテキスト
    /// </summary>
    public class InternshipDbContext : DbContext
    {
        /// <summary>
        /// 環境
        /// </summary>
        public DbSet<Entities.Environment> Environment { get; set; }

        /// <summary>
        /// ファン
        /// </summary>
        public DbSet<Entities.Fan> Fan { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="options">オプション</param>
        public InternshipDbContext(DbContextOptions options) : base(options)
        {
        }
    }
}
