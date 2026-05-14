using System;
using System.Collections.Generic;
using System.Linq;

namespace LAB18
{
    public class OneDimensionalResult
    {
        public int MaxAbsNumber { get; set; }
        public double MaxAbsValue { get; set; }
        public double SumAfterFirstPositive { get; set; }
        public double[] TransformedArray { get; set; }
    }

    public class TwoDimensionalResult
    {
        public int SumMainCorners { get; set; }
        public double AverageFourCorners { get; set; }
    }

    public static class ArrayProcessor
    {
        public static OneDimensionalResult ProcessOneDimensionalArray(double[] array, int leftBorder, int rightBorder)
        {
            if (array == null || array.Length == 0)
            {
                throw new ArgumentException("Масив не може бути порожнім.");
            }

            if (leftBorder > rightBorder)
            {
                int temp = leftBorder;
                leftBorder = rightBorder;
                rightBorder = temp;
            }

            int maxAbsIndex = FindMaxAbsIndex(array);
            double sumAfterFirstPositive = CalculateSumAfterFirstPositive(array);
            double[] transformedArray = TransformArray(array, leftBorder, rightBorder);

            return new OneDimensionalResult
            {
                MaxAbsNumber = maxAbsIndex + 1,
                MaxAbsValue = array[maxAbsIndex],
                SumAfterFirstPositive = sumAfterFirstPositive,
                TransformedArray = transformedArray
            };
        }

        public static TwoDimensionalResult ProcessTwoDimensionalArray(int[,] matrix)
        {
            if (matrix == null)
            {
                throw new ArgumentException("Матриця не може бути порожньою.");
            }

            int rows = matrix.GetLength(0);
            int columns = matrix.GetLength(1);

            if (rows < 2 || columns < 2)
            {
                throw new ArgumentException("Матриця повинна мати мінімум 2 рядки та 2 стовпці.");
            }

            int upperLeft = matrix[0, 0];
            int upperRight = matrix[0, columns - 1];
            int lowerLeft = matrix[rows - 1, 0];
            int lowerRight = matrix[rows - 1, columns - 1];

            int sumMainCorners = upperLeft + lowerRight;
            double averageFourCorners = (upperLeft + upperRight + lowerLeft + lowerRight) / 4.0;

            return new TwoDimensionalResult
            {
                SumMainCorners = sumMainCorners,
                AverageFourCorners = averageFourCorners
            };
        }

        private static int FindMaxAbsIndex(double[] array)
        {
            int maxIndex = 0;
            double maxAbs = Math.Abs(array[0]);

            for (int i = 1; i < array.Length; i++)
            {
                double currentAbs = Math.Abs(array[i]);

                if (currentAbs > maxAbs)
                {
                    maxAbs = currentAbs;
                    maxIndex = i;
                }
            }

            return maxIndex;
        }

        private static double CalculateSumAfterFirstPositive(double[] array)
        {
            int firstPositiveIndex = -1;

            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] > 0)
                {
                    firstPositiveIndex = i;
                    break;
                }
            }

            if (firstPositiveIndex == -1 || firstPositiveIndex == array.Length - 1)
            {
                return 0;
            }

            double sum = 0;

            for (int i = firstPositiveIndex + 1; i < array.Length; i++)
            {
                sum += array[i];
            }

            return sum;
        }

        private static double[] TransformArray(double[] array, int leftBorder, int rightBorder)
        {
            List<double> firstGroup = new List<double>();
            List<double> secondGroup = new List<double>();

            foreach (double value in array)
            {
                int integerPart = (int)Math.Truncate(value);

                if (integerPart >= leftBorder && integerPart <= rightBorder)
                {
                    firstGroup.Add(value);
                }
                else
                {
                    secondGroup.Add(value);
                }
            }

            return firstGroup.Concat(secondGroup).ToArray();
        }
    }
}