using Internship.Repositories.Base;
using System.Linq;

namespace Internship.Repositories
{
    /// <summary>
    /// ファンリポジトリ
    /// </summary>
    public class FanRepository : BaseRepository<Entities.Fan>
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="dbContext">DBコンテキスト</param>
        public FanRepository(InternshipDbContext dbContext) : base(dbContext)
        {
        }

        /// <summary>
        /// 最新取得
        /// </summary>
        /// <returns>ファンエンティティ</returns>
        public Entities.Fan FindLatest()
        {
            return this.DbContext.Fan.OrderByDescending(x => x.DataTime).FirstOrDefault();
        }
    }
}
