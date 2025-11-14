using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Markup;

namespace HW_4_21_ImageSharePassword.Data
{
    public class ImageRepository
    {
        private readonly string _connectionString;
        public ImageRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public Image GetImage(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            using var cmd = connection.CreateCommand();
            cmd.CommandText = "SELECT * FROM Images WHERE Id = @id";
            cmd.Parameters.AddWithValue("@id", id);
            connection.Open();

            var reader = cmd.ExecuteReader();
            reader.Read();

            return new Image()
            {
                Id = (int)reader["Id"],
                ImageLocation = (string)reader["ImageLocation"],
                Password = (string)reader["Password"]
            };
        }

        public void AddImage(Image image)
        {
            using var connection = new SqlConnection(_connectionString);
            using var cmd = connection.CreateCommand();
            cmd.CommandText = @"INSERT INTO Images 
                                VALUES(@imageLocation, @password)
                                SELECT Scope_Identity()";
            cmd.Parameters.AddWithValue("@imageLocation", image.ImageLocation);
            cmd.Parameters.AddWithValue("@password", image.Password);
            connection.Open();

            image.Id = (int)(decimal)cmd.ExecuteScalar();
        }
    }
}
