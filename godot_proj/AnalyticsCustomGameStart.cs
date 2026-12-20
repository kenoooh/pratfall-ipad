using System;

public record struct AnalyticsCustomGameStart
{
	public int PlayerNum { get; set; }

	public Guid GameplayId { get; set; }

	public Guid RunId { get; set; }

	public string SeedString { get; set; }

	public int S1 { get; set; }

	public int S2 { get; set; }

	public int S3 { get; set; }

	public int S4 { get; set; }

	public int S5 { get; set; }

	public int S6 { get; set; }

	public int S7 { get; set; }

	public int S8 { get; set; }

	public int S9 { get; set; }

	public int S10 { get; set; }

	public int S11 { get; set; }

	public int S12 { get; set; }

	public int S13 { get; set; }

	public int S14 { get; set; }

	public int S15 { get; set; }

	public int S16 { get; set; }

	public int S17 { get; set; }

	public int S18 { get; set; }

	public int S19 { get; set; }

	public int S20 { get; set; }

	public int S21 { get; set; }

	public int S22 { get; set; }

	public int S23 { get; set; }

	public int S24 { get; set; }

	public int S25 { get; set; }

	public int S26 { get; set; }

	public int S27 { get; set; }

	public int S28 { get; set; }

	public int S29 { get; set; }

	public int S30 { get; set; }

	public int S31 { get; set; }

	public int S101 { get; set; }

	public int S102 { get; set; }

	public int S103 { get; set; }

	public int S104 { get; set; }

	public int S105 { get; set; }

	public int S106 { get; set; }

	public int S107 { get; set; }

	public int S200 { get; set; }

	public int S201 { get; set; }

	public int S202 { get; set; }

	public int S203 { get; set; }

	public int S204 { get; set; }

	public int S205 { get; set; }

	public int S206 { get; set; }

	public int S300 { get; set; }

	public int S301 { get; set; }

	public int S302 { get; set; }

	public int S303 { get; set; }

	public int S304 { get; set; }

	public int S305 { get; set; }

	public int S306 { get; set; }

	public int S307 { get; set; }

	public int S308 { get; set; }

	public int S309 { get; set; }

	public int S310 { get; set; }

	public int S311 { get; set; }

	public int S312 { get; set; }

	public int S313 { get; set; }

	public int S314 { get; set; }

	public int S315 { get; set; }

	public int S316 { get; set; }

	public int S317 { get; set; }

	public int S318 { get; set; }

	public int S319 { get; set; }

	public int S320 { get; set; }

	public int S321 { get; set; }

	public int S322 { get; set; }

	public int S400 { get; set; }

	public int S401 { get; set; }

	public int S402 { get; set; }

	public int S403 { get; set; }

	public int S404 { get; set; }

	public int S405 { get; set; }

	public int S406 { get; set; }

	public int S407 { get; set; }

	public int S408 { get; set; }

	public int S409 { get; set; }

	public int S410 { get; set; }

	public int S411 { get; set; }

	public int S412 { get; set; }

	public int S413 { get; set; }

	public int S414 { get; set; }

	public int S415 { get; set; }

	public int S416 { get; set; }

	public int Hash { get; set; }

	public int GetHash()
	{
		return HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(HashCode.Combine(0, S1), S2), S3), S4), S5), S6), S7), S8), S9), S10), S11), S12), S13), S14), S15), S16), S17), S18), S19), S20), S21), S22), S23), S24), S25), S26), S27), S28), S29), S30), S31), S101), S102), S103), S104), S105), S106), S107), S200), S201), S202), S203), S204), S205), S206), S300), S301), S302), S303), S304), S305), S306), S307), S308), S309), S310), S311), S312), S313), S314), S315), S316), S317), S318), S319), S320), S321), S322), S400), S401), S402), S403), S404), S405), S406), S407), S408), S409), S410), S411), S412), S413), S414), S415), S416);
	}
}
