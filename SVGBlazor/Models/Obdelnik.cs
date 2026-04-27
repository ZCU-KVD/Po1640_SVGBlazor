namespace SVGBlazor.Models
{
	public class Obdelnik: Obrazec
	{
		public int Sirka { get; set; }
		public int Vyska { get; set; }

		public override string Vykresli() => $"<rect width=\"{Sirka}\" height=\"{Vyska}\" x=\"{X}\" y=\"{Y}\" fill=\"{Barva}\" stroke=\"{(Vybrano ? "black" : "none")}\" stroke-width=\"3\"/>";
	}
}
