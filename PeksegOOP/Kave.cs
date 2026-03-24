using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PeksegOOP
{
	internal class Kave : IArlap
	{
		private bool habosE;

		public Kave(bool habosE)
		{
			this.habosE = habosE;
		}

		public bool HabosE { get => habosE; set => habosE = value; }

		public double MennyibeKerul()
		{
			return habosE? 1.5*ArlapAdatok.CSESZEKAVE : ArlapAdatok.CSESZEKAVE;
		}

		public override string ToString()
		{
			return (habosE? "Habos" : "Nem habos") + $" kávé - {MennyibeKerul()}Ft";
		}
	}
}
