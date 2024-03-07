using System.Drawing;
using ZedGraph;

namespace Digestor_Suplente_y_Colon.View
{
    public class ZedGraphManager
    {
        ZedGraphControl zgc;                        //Objeto gráfica
        public GraphPane myPane;                    //Objeto panel de gráfica
        public LineItem myCurve;                    //Objeto curva para ser dibujado en la gráfica
        public LineItem myReference;                //Objeto curva que hará de referencia o de límite;
        public string Title;                        //Título de la gráfica
        public string Xaxis;                        //Título del ejex de la gráfica
        public string Yaxis;                        //Título del ejey de la gráfica
        PointPairList list = new PointPairList();   //Lista de puntos almacenada. De momento no lo uso.


        public ZedGraphManager(ZedGraphControl zgc_, string Title_, string Xaxis_, string Yaxis_)
        {
            Title = Title_;
            Xaxis = Xaxis_;
            Yaxis = Yaxis_;

            zgc = zgc_;

            myPane = zgc_.GraphPane;

            // Set the titles and axis labels
            myPane.Title.Text = Title;
            myPane.XAxis.Title.Text = Xaxis;
            myPane.YAxis.Title.Text = Yaxis;

            //Generate a blue curve with circle symbols, and "My Curve 2" in the legend
            myCurve = myPane.AddCurve(Title, list, Color.Blue, SymbolType.Circle);
            // Fill the area under the curve with a white-red gradient at 45 degrees
            myCurve.Line.Fill = new Fill(Color.White, Color.Red, 45F);
            // Make the symbols opaque by filling them with whiteGO
            myCurve.Symbol.Fill = new Fill(Color.White);
            // Fill the axis background with a color gradient
            myPane.Chart.Fill = new Fill(Color.White, Color.LightGoldenrodYellow, 45F);
            // Fill the pane background with a color gradient
            myPane.Fill = new Fill(Color.White, Color.FromArgb(220, 220, 255), 45F);
            // Calculate the Axis Scale Ranges
            zgc.AxisChange();
        }

        public void AddPoint(double x, double y)
        {
            list.Add(x, y);
            myCurve.AddPoint(x, y);

            RefreshGraph();
        }

        public void ClearCurve()
        {
            myCurve.Clear();

        }

        private void RefreshGraph()
        {
            zgc.AxisChange();
            zgc.Invalidate();
        }
    }
}
