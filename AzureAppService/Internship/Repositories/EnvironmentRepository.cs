using Internship.Repositories.Base;
using System.Linq;

namespace Internship.Repositories
{
    /// <summary>
    /// 環境リポジトリ
    /// </summary>
    public class EnvironmentRepository : BaseRepository<Entities.Environment>
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="dbContext">DBコンテキスト</param>
        public EnvironmentRepository(InternshipDbContext dbContext) : base(dbContext)
        {
        }

        /// <summary>
        /// 最新取得
        /// </summary>
        /// <returns>環境エンティティ</returns>
        public Entities.Environment FindLatest()
        {
            return this.DbContext.Environment.OrderByDescending(x => x.DataTime).FirstOrDefault();
        }
    }
}
