using System;
using System.Globalization;
using System.Windows.Forms;

namespace Lab16Vectors
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private bool TryReadVector(
            TextBox txtX1, TextBox txtY1, TextBox txtZ1,
            TextBox txtX2, TextBox txtY2, TextBox txtZ2,
            out Vector3D vector)
        {
            vector = null;

            bool ok1 = double.TryParse(txtX1.Text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double x1);
            bool ok2 = double.TryParse(txtY1.Text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double y1);
            bool ok3 = double.TryParse(txtZ1.Text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double z1);
            bool ok4 = double.TryParse(txtX2.Text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double x2);
            bool ok5 = double.TryParse(txtY2.Text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double y2);
            bool ok6 = double.TryParse(txtZ2.Text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double z2);

            if (!(ok1 && ok2 && ok3 && ok4 && ok5 && ok6))
            {
                MessageBox.Show("Введіть коректні числові значення.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            vector = new Vector3D(x1, y1, z1, x2, y2, z2);
            return true;
        }

        private bool TryReadBothVectors(out Vector3D v1, out Vector3D v2)
        {
            v1 = null;
            v2 = null;

            bool firstOk = TryReadVector(txtV1X1, txtV1Y1, txtV1Z1, txtV1X2, txtV1Y2, txtV1Z2, out v1);
            if (!firstOk) return false;

            bool secondOk = TryReadVector(txtV2X1, txtV2Y1, txtV2Z1, txtV2X2, txtV2Y2, txtV2Z2, out v2);
            if (!secondOk) return false;

            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (TryReadBothVectors(out Vector3D v1, out Vector3D v2))
            {
                Vector3D result = v1 + v2;
                lblResult.Text = "Результат: " + result.ToString();
                lblCount.Text = "Створено об'єктів: " + Vector3D.ObjectsCount;
            }
        }

        private void btnSubtract_Click(object sender, EventArgs e)
        {
            if (TryReadBothVectors(out Vector3D v1, out Vector3D v2))
            {
                Vector3D result = v1 - v2;
                lblResult.Text = "Результат: " + result.ToString();
                lblCount.Text = "Створено об'єктів: " + Vector3D.ObjectsCount;
            }
        }

        private void btnDotProduct_Click(object sender, EventArgs e)
        {
            if (TryReadBothVectors(out Vector3D v1, out Vector3D v2))
            {
                double result = v1.DotProduct(v2);
                lblResult.Text = "Результат: " + result.ToString("0.###");
                lblCount.Text = "Створено об'єктів: " + Vector3D.ObjectsCount;
            }
        }

        private void btnLength1_Click(object sender, EventArgs e)
        {
            if (TryReadVector(txtV1X1, txtV1Y1, txtV1Z1, txtV1X2, txtV1Y2, txtV1Z2, out Vector3D v1))
            {
                lblResult.Text = "Результат: |V1| = " + v1.Length().ToString("0.###");
                lblCount.Text = "Створено об'єктів: " + Vector3D.ObjectsCount;
            }
        }

        private void btnLength2_Click(object sender, EventArgs e)
        {
            if (TryReadVector(txtV2X1, txtV2Y1, txtV2Z1, txtV2X2, txtV2Y2, txtV2Z2, out Vector3D v2))
            {
                lblResult.Text = "Результат: |V2| = " + v2.Length().ToString("0.###");
                lblCount.Text = "Створено об'єктів: " + Vector3D.ObjectsCount;
            }
        }

        private void btnCos_Click(object sender, EventArgs e)
        {
            if (TryReadBothVectors(out Vector3D v1, out Vector3D v2))
            {
                double result = v1.CosAngle(v2);
                lblResult.Text = "Результат: cos = " + result.ToString("0.###");
                lblCount.Text = "Створено об'єктів: " + Vector3D.ObjectsCount;
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtV1X1.Clear();
            txtV1Y1.Clear();
            txtV1Z1.Clear();
            txtV1X2.Clear();
            txtV1Y2.Clear();
            txtV1Z2.Clear();

            txtV2X1.Clear();
            txtV2Y1.Clear();
            txtV2Z1.Clear();
            txtV2X2.Clear();
            txtV2Y2.Clear();
            txtV2Z2.Clear();

            lblResult.Text = "Результат:";
            lblCount.Text = "Створено об'єктів: " + Vector3D.ObjectsCount;
        }
    }
}