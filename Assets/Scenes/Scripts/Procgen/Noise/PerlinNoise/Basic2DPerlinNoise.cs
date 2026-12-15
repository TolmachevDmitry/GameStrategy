using System.Numerics;
using UnityEngine;
using System.Linq;
using Random = UnityEngine.Random;

public class Basic2DPerlinNoise
{
    int squaresPerQuadrant;
    float squareSize;
    int cellPerSquare;

    public Basic2DPerlinNoise(int squaresPerQuadrant, float squareSize, int cellPerSquare)
    {
        this.squaresPerQuadrant = squaresPerQuadrant;
        this.squareSize = squareSize;
        this.cellPerSquare = cellPerSquare;
    }

    private VectorXZ[] InitializeE()
    {
        return new VectorXZ[]
            {
                new VectorXZ(0, 1),
                new VectorXZ(0, -1),
                new VectorXZ(1, 0),
                new VectorXZ(-1, 0)
            };
    }

    void ShuffleArray(int[] array)
    {
        for (int i = array.Length - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            int temp = array[i];
            array[i] = array[j];
            array[j] = temp;
        }
    }

    // Initialization of base array
    private int[] InitializeBaseArray()
    {
        int len = 256;
        int[] r = Enumerable.Range(0, len).ToArray();
        
        ShuffleArray(r);
        
        return r.Concat(r).ToArray();
    }

    private VectorXZ GetAVector(VectorXZ[] E, int[] r, int x, int z)
    {
        return E[r[r[x % 256] + z % 256] % 4];
    }

    private AVectors GetAVectors(VectorXZ[] E, int[] r, int x, int z)
    {
        return new AVectors(
            GetAVector(E, r, x, z + 1),
            GetAVector(E, r, x + 1, z + 1),
            GetAVector(E, r, x, z),
            GetAVector(E, r, x + 1, z)
        );
    }

    private float[] GetSquarePointSet()
    {
        float[] squarePointSet = new float[cellPerSquare + 1];

        float d = squareSize / cellPerSquare;

        for (int i = 0; i <= cellPerSquare; i++)
        {
            squarePointSet[i] = i * d;
        }

        return squarePointSet;
    }

    private BVectors[,] InitializeGridBVectors() {
        float[] squarePointSet = GetSquarePointSet();
        BVectors[,] bVectors = new BVectors[squarePointSet.Length, squarePointSet.Length];

        for (int i = 0; i < squarePointSet.Length; i++)
        {
            for (int j = 0; j < squarePointSet.Length; j++)
            {
                bVectors[i, j] = new BVectors(squarePointSet[i], squarePointSet[j], squareSize);
            }
        }

        return bVectors;
    }

    private float ScalarProduct(VectorXZ a, VectorXZ b)
    {
        return a.x * b.x + a.z * b.z;
    }

    private CVectors GetCVectors(AVectors aVec, BVectors bVec)
    {
        return new CVectors(
            ScalarProduct(aVec.a00, bVec.b00),
            ScalarProduct(aVec.a01, bVec.b01),
            ScalarProduct(aVec.a10, bVec.b10),
            ScalarProduct(aVec.a11, bVec.b11)
        );
    }

    // Smoothing function
    private float F(float t)
    {
        return t * t * t * (6 * t * t - 15 * t + 10);
    }

    // Interpolation function
    private float G(float a, float b, float t)
    {
        return a + (b - a) * t;
    }

    private float[] calculateAlpha()
    {
        float[] alpha = GetSquarePointSet();

        for (int i = 0; i < alpha.Length; i++)
        {
            alpha[i] = F(alpha[i] / squareSize);
        }

        return alpha;
    }

    public float[,] calculateNoise()
    {
        int squaresPerAxis = 2 * squaresPerQuadrant;
        int pointsPerAxis = squaresPerAxis * cellPerSquare + 1;
        int pointsPerSquare = cellPerSquare + 1;

        VectorXZ[] E = InitializeE();
        int[] r = InitializeBaseArray();
        BVectors[,] b = InitializeGridBVectors();

        float[,] Y = new float[pointsPerAxis, pointsPerAxis];

        float[] alpha = calculateAlpha();

        for (int i = 0; i < squaresPerAxis; i++)
        {
            for (int j = 0; j < squaresPerAxis; j++)
            {
                AVectors a = GetAVectors(E, r, i, j);
                for (int p = 0; p < pointsPerSquare * pointsPerSquare; p++)
                {
                    CVectors cVec = GetCVectors(a, b[p % pointsPerSquare, p / pointsPerSquare]);
                    float cx1 = G(cVec.c10, cVec.c11, alpha[p % pointsPerSquare]);
                    float cx2 = G(cVec.c00, cVec.c01, alpha[p % pointsPerSquare]);
                    Y[j * cellPerSquare + p / pointsPerSquare, i * cellPerSquare + p % pointsPerSquare] = G(cx1, cx2, alpha[p / pointsPerSquare]);
                }
            }
        }

        return Y;
    }
}