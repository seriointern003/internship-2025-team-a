namespace Internship.Repositories.Interfaces
{
    /// <summary>
    /// リポジトリインターフェース
    /// </summary>
    /// <typeparam name="T">エンティティの型</typeparam>
    public interface IRepository<T>
    {
        /// <summary>
        /// 追加
        /// </summary>
        /// <param name="item">エンティティ</param>
        public void Add(T item);

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="item">エンティティ</param>
        public void Update(T item);

        /// <summary>
        /// 削除
        /// </summary>
        /// <param name="item">エンティティ</param>
        public void Remove(T item);
    }
}
