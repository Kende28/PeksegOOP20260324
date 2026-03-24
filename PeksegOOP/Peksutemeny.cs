using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PeksegOOP
{
	public abstract class Peksutemeny : IArlap
	{
		protected double mennyiseg;
		protected double alapar;


		protected Peksutemeny(double mennyiseg, double alapar)
		{
			this.mennyiseg = mennyiseg;
			this.alapar = alapar;
		}

		public double Mennyiseg
		{
			get => mennyiseg;
			set
			{
				if (value < 0)
				{
					throw new ArgumentException("A mennyiség nem lehet negatív");
				}

				mennyiseg = value;
			}
		}
		public double Alapar { get => alapar; set
			{
				if (value < 0)
				{
					throw new ArgumentException("A mennyiség nem lehet negatív");
				}
				alapar = value;
			}
		}

		public abstract void Megkostol();

		public double MennyibeKerul()
		{
			return this.alapar * this.mennyiseg;
		}

		public override string ToString()
		{
			return $"{this.alapar}Ft {this.mennyiseg} = {this.MennyibeKerul()}Ft";
		}
	}
}
