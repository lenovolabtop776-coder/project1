using System.Diagnostics;

namespace project_algorithm_2
{
    public partial class Form1 : Form
    {




        internal static class Program
        {
            [STAThread]
            static void Main()
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new Form1());
            }
        }


        public Form1()
        {
            InitializeComponent();
        }
        void BubbleSort(int[] a)
        {
            for (int i = 0; i < a.Length - 1; i++)
            {
                for (int j = 0; j < a.Length - i - 1; j++)
                {
                    if (a[j] > a[j + 1])
                    {
                        int temp = a[j];
                        a[j] = a[j + 1];
                        a[j + 1] = temp;
                    }
                }
            }
        }
        void SelectionSort(int[] a)
        {
            for (int i = 0; i < a.Length - 1; i++)
            {
                int minIndex = i;

                for (int j = i + 1; j < a.Length; j++)
                {
                    if (a[j] < a[minIndex])
                    {
                        minIndex = j;
                    }
                }

                int temp = a[i];
                a[i] = a[minIndex];
                a[minIndex] = temp;
            }
        }
        void InsertionSort(int[] a)
        {
            for (int i = 1; i < a.Length; i++)
            {
                int key = a[i];
                int j = i - 1;

                while (j >= 0 && a[j] > key)
                {
                    a[j + 1] = a[j];
                    j--;
                }

                a[j + 1] = key;
            }
        }
        void Merge(int[] a, int left, int mid, int right)
        {
            int n1 = mid - left + 1;
            int n2 = right - mid;

            int[] L = new int[n1];
            int[] R = new int[n2];

            for (int i = 0; i < n1; i++)
                L[i] = a[left + i];

            for (int j = 0; j < n2; j++)
                R[j] = a[mid + 1 + j];

            int x = 0, y = 0;
            int k = left;

            while (x < n1 && y < n2)
            {
                if (L[x] <= R[y])
                {
                    a[k] = L[x];
                    x++;
                }
                else
                {
                    a[k] = R[y];
                    y++;
                }
                k++;
            }

            while (x < n1)
            {
                a[k] = L[x];
                x++;
                k++;
            }

            while (y < n2)
            {
                a[k] = R[y];
                y++;
                k++;
            }
        }
        void MergeSort(int[] a, int left, int right)
        {
            if (left < right)
            {
                int mid = (left + right) / 2;

                MergeSort(a, left, mid);
                MergeSort(a, mid + 1, right);

                Merge(a, left, mid, right);
            }
        }
        int Partition(int[] a, int low, int high)
        {
            int pivot = a[high];

            int i = low - 1;

            for (int j = low; j < high; j++)
            {
                if (a[j] < pivot)
                {
                    i++;

                    int temp = a[i];
                    a[i] = a[j];
                    a[j] = temp;
                }
            }

            int temp2 = a[i + 1];
            a[i + 1] = a[high];
            a[high] = temp2;

            return i + 1;
        }
        void QuickSort(int[] a, int low, int high)
        {
            if (low < high)
            {
                int pi = Partition(a, low, high);

                QuickSort(a, low, pi - 1);
                QuickSort(a, pi + 1, high);
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            int size = (int)numElements.Value;
            a = new int[size];
            Random rand = new Random();
            for (int i = 0; i < size; i++)
            {
                a[i] = rand.Next(1, 1000);

            }
            lblViewMessege.Text = $"✔️ تم التوليد المصفوفة";
        }
        private int[] a;
        private void btnTest_Click(object sender, EventArgs e)
        {
            if (a == null || a.Length == 0)
            {
                MessageBox.Show("الرجاء توليد المصفوفة العشوائية أولا ");
                return;
            }
            Stopwatch sw = new Stopwatch();
            double BubbleTime, SelectionTime, InsertionTime, MergeTime, QuickTime;

            int[] arryForBubble = (int[])a.Clone();
            sw.Restart();
            BubbleSort(arryForBubble);
            sw.Stop();
            BubbleTime = sw.Elapsed.TotalMilliseconds;
            lbl_Bubble_Time.Text = BubbleTime.ToString() + "ms";


            int[] arryForSelection = (int[])a.Clone();
            sw.Restart();
            SelectionSort(arryForSelection);
            sw.Stop();
            SelectionTime = sw.Elapsed.TotalMilliseconds;
            lbl_Selection_Time.Text = SelectionTime.ToString() + "ms";


            int[] arryForInsertion = (int[])a.Clone();
            sw.Restart();
            InsertionSort(arryForInsertion);
            sw.Stop();
            InsertionTime = sw.Elapsed.TotalMilliseconds;
            lbl_Insertion_Time.Text = InsertionTime.ToString() + "ms";

            int[] arryForMerge = (int[])a.Clone();
            sw.Restart();
            MergeSort(arryForMerge, 0, a.Length - 1);
            sw.Stop();
            MergeTime = sw.Elapsed.TotalMilliseconds;
            lbl_Merge_Time.Text = MergeTime.ToString() + "ms";

            int[] arryForQuick = (int[])a.Clone();
            sw.Restart();
            QuickSort(arryForQuick, 0, a.Length - 1);
            sw.Stop();
            QuickTime = sw.Elapsed.TotalMilliseconds;
            lbl_Quick_Time.Text = QuickTime.ToString() + "ms";


            double[] allTime = { BubbleTime, SelectionTime, InsertionTime, MergeTime, QuickTime };
            String[] allNames = { "Bubble Sort", "Selection Sort", "Isertion Sort", "Merge Sort", "Quick Sort" };
            double minTime = allTime[0];
            int bastIndex = 0;
            for (int i = 1; i < allTime.Length; i++)
            {
                if (allTime[i] < minTime)
                {
                    minTime = allTime[i];
                    bastIndex = i;
                }
            }

            lblminTime.Text = minTime.ToString() + "ms";


            string bestName = allNames[bastIndex];
            lblBest.Text = bestName;
        }

        private void lblBest_Click(object sender, EventArgs e)
        {

        }

        private void lblminTime_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void lbl_Bubble_Time_Click(object sender, EventArgs e)
        {

        }

        private void panel9_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lbl_Selection_Time_Click(object sender, EventArgs e)
        {

        }
    }
}
