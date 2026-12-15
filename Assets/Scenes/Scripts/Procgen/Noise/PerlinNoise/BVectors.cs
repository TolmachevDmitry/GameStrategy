public class BVectors
{
    public VectorXZ b00;
    public VectorXZ b01;
    public VectorXZ b10;
    public VectorXZ b11;

    public BVectors(float x, float z, float squareSize) {
        b00 = new VectorXZ(x, z - squareSize);
        b01 = new VectorXZ(x - squareSize, z - squareSize);
        b10 = new VectorXZ(x, z);
        b11 = new VectorXZ(x - squareSize, z);
    }
}