using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PeksegOOP
{
	internal class Adatbazis
	{
		private readonly string ConnectionString = "Server=localhost;Database=pekseg;Uid=root;Pwd=;";

		public bool Felvesz(IArlap arlap, string tipus)
		{
			try
			{
				using var conn = new MySqlConnection(ConnectionString);
				conn.Open();
				if (tipus == "Kave")
				{
					Kave kave = (Kave)arlap;
					string query = "INSERT INTO termekek (`Tipus`, `HabosE`) VALUES ('Kave', @habos)";
					using var cmd = new MySqlCommand(query, conn);
					cmd.Parameters.AddWithValue("@habos", kave.HabosE);
					cmd.ExecuteNonQuery();
				}
				else if (tipus == "Pogacsa")
				{
					Pogacsa pogacsa = (Pogacsa)arlap;
					string query = "INSERT INTO termekek (`Tipus`, `Mennyiseg`, `Alapar`) VALUES ('Pogacsa', @alapar, @mennyiseg)";
					using var cmd = new MySqlCommand(query, conn);
					cmd.Parameters.AddWithValue("@alapar", pogacsa.Alapar);
					cmd.Parameters.AddWithValue("@mennyiseg", pogacsa.Mennyiseg);
					cmd.ExecuteNonQuery();
				}
				return true;
			}
			catch (Exception ex)
			{
				throw new Exception("Hiba az adatbázis betöltése során: " + ex.Message);
			}
		}

		public List<IArlap> Betolt()
		{
			List<IArlap> lista = new List<IArlap>();

			try
			{
				using var conn = new MySqlConnection(ConnectionString);
				conn.Open();
				string query = "SELECT * FROM termekek";
				using var cmd = new MySqlCommand(query, conn);
				using var reader = cmd.ExecuteReader();
				
				while (reader.Read())
				{
					string tipus = reader.GetString("Tipus");
					
					if (tipus == "Pogacsa")
					{
						double alapar = reader.GetDouble("Alapar");
						double mennyiseg = reader.GetDouble("Mennyiseg");

						lista.Add(new Pogacsa(mennyiseg, alapar));
					}
					else if (tipus == "Kave")
					{
						bool habosE = reader["HabosE"] != DBNull.Value && Convert.ToInt32(reader["HabosE"]) == 1;

						lista.Add(new Kave(habosE));
					}
				}
			}
			catch (Exception ex)
			{
				throw new Exception("Hiba az adatbázis betöltése során: " + ex.Message);
			}

			return lista;
		}

	}
}
