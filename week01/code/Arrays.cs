using System;

public class Arrays
{
    // MultiplesOf function:
    // Plan:
    // Step 1: Check if count is less than or equal to 0. If so, return an empty array.
    // Step 2: Create a new array of size 'count' to hold the multiples.
    // Step 3: Loop from 0 up to count - 1.
    // Step 4: For each index i, calculate start * (i + 1).
    // Step 5: Store the result in the array at position i.
    // Step 6: After the loop finishes, return the array.

    public static double[] MultiplesOf(double start, int count)
    {
        if (count <= 0)
        {
            return new double[0];
        }

        double[] result = new double[count];

        for (int i = 0; i < count; i++)
        {
            result[i] = start * (i + 1);
        }

        return result;
    }
}
