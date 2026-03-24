using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PeksegOOP
{
	internal class Pogacsa : Peksutemeny
	{
		public Pogacsa(double mennyiseg, double alapar) : base(mennyiseg, alapar)
		{
		}

		public override void Megkostol()
		{
			if (this.mennyiseg > 0)
			{
				this.mennyiseg--;
			}
		}

		public override string ToString()
		{
			return $"Pogácsa: " + base.ToString();
		}
	}
}
