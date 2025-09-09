using Internship.Repositories.Interfaces;

namespace Internship.Repositories.Base
{
    /// <summary>
    /// リポジトリの基底クラス
    /// </summary>
    public class BaseRepository<T> :  IRepository<T>
    {
        /// <summary>
        /// DBコンテキスト
        /// </summary>
        protected InternshipDbContext DbContext = null;

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="dbContext">DBコンテキスト</param>
        public BaseRepository(InternshipDbContext dbContext)
        {
            this.DbContext = dbContext;
        }

        /// <summary>
        /// 追加
        /// </summary>
        /// <param name="item">エンティティ</param>
        public void Add(T item)
        {
            this.DbContext.Add(item);
            this.DbContext.SaveChanges();
        }

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="item">エンティティ</param>
        public void Update(T item)
        {
            this.DbContext.Update(item);
            this.DbContext.SaveChanges();
        }

        /// <summary>
        /// 削除
        /// </summary>
        /// <param name="item">エンティティ</param>
        public void Remove(T item)
        {
            this.DbContext.Remove(item);
            this.DbContext.SaveChanges();
        }
    }
}
