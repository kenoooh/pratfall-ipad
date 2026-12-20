public class DualContourQuad
{
	public int v0;

	public int v1;

	public int v2;

	public int v3;

	public DualContourQuad(int v0, int v1, int v2, int v3)
	{
		this.v0 = v0;
		this.v1 = v1;
		this.v2 = v2;
		this.v3 = v3;
	}

	public DualContourQuad Swap(bool swap)
	{
		if (swap)
		{
			return new DualContourQuad(v0, v3, v2, v1);
		}
		return this;
	}
}
