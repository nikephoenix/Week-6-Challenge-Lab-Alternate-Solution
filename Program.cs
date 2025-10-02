// See https://aka.ms/new-console-template for more information

/*You are given an n x n 2D matrix representing an image, rotate the image by 90 degrees (clockwise).

You have to rotate the image in-place, which means you have to modify the input 2D matrix directly. DO NOT allocate another 2D matrix and do the rotation.*/

public class MatrixRotation
{
    // Function to rotate a matrix by 90 degrees clockwise
    static void RotateMatrix(List<List<int>> mat)
    {
        int n = mat.Count;      // Number of rows in the original matrix
        int m = mat[0].Count;   // Number of columns in the original matrix

        // Create a new matrix with dimensions swapped (m x n)
        List<List<int>> newMat = new List<List<int>>();
        for (int i = 0; i < m; i++)
        {
            newMat.Add(new List<int>());
            for (int j = 0; j < n; j++)
            {
                newMat[i].Add(0);
            }
        }

        // Fill the new matrix with rotated values
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < m; j++)
            {
                newMat[j][n - i - 1] = mat[i][j];
            }
        }

        // Replace the original matrix with the rotated matrix
        mat.Clear();
        mat.AddRange(newMat);
    }

    // Function to display a matrix
    static void DisplayMatrix(List<List<int>> mat)
    {
        int n = mat.Count;      // Number of rows in the matrix
        int m = mat[0].Count;   // Number of columns in the matrix
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < m; j++)
            {
                Console.Write(mat[i][j] + " ");
            }
            Console.WriteLine();
        }
        Console.WriteLine();
    }

    static void Main(string[] args)
    {
        // Test Case 1: Define a 3x3 matrix
        List<List<int>> mat = new List<List<int>>
        {
            new List<int> { 1, 2, 3 },
            new List<int> { 4, 5, 6 },
            new List<int> { 7, 8, 9 },
        };

        // Test Case 2: Define a 4x4 matrix
        List<List<int>> mat2 = new List<List<int>>
        {
            new List<int> { 5, 1, 9, 11},
            new List<int> { 2, 4, 8, 10 },
            new List<int> { 13, 3, 6, 7 },
            new List<int> { 15, 14, 12, 16 },
        };

        // Function call to rotate the matrix
        RotateMatrix(mat);

        // Display the rotated matrix
        DisplayMatrix(mat);

        // Function call to rotate the second matrix
        RotateMatrix(mat2);

        // Display the rotated second matrix
        DisplayMatrix(mat2);
    }
}
