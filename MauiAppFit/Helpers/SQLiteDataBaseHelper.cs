using MauiAppFit.Models;
using SQLite;

namespace MauiAppFit.Helpers
{
    public class SQLiteDataBaseHelper
    {
        readonly SQLiteAsyncConnection _db;

        public SQLiteDataBaseHelper(string dbPath)
        {
            _db = new SQLiteAsyncConnection(dbPath);
            _db.CreateTableAsync<Atividade>().Wait();
        }

        public async Task<List<Atividade>> GetAllRows()
        {
            return await _db.Table<Atividade>().OrderByDescending(a => a.Id).ToListAsync();
        }

        public async Task<Atividade> GetById(int id)
        {
            return await _db.Table<Atividade>().FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<int> InsertAtividade(Atividade atividade)
        {
            return await _db.InsertAsync(atividade);
        }

        public Task<List<Atividade>> Update(Atividade model)
        {
            string sql = "UPDATE Atividade SET Descricao=?, Data=?, Peso=?, Observacoes=? WHERE Id=?";

            return _db.QueryAsync<Atividade>(sql, model.Descricao, model.Data, model.Peso, model.Observacoes, model.Id);

        }

        public Task<int> Delete(int id)
        {
            return _db.Table<Atividade>().DeleteAsync(i => i.Id == id);
        }

        public Task<List<Atividade>> Search(string query)
        {
            string sql = "SELECT * FROM Atividade WHERE Descricao Like '%" + query + "%'";

            return _db.QueryAsync<Atividade>(sql);
        }
    }
}
