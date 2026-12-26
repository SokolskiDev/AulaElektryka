using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Aula_w_Elektryku.Models
{
    public class ExportPDF
    {
        public void GeneratePDFExclude(string year)
        {/*
            try
            {
                string location = $".\\AulaRezerwacje_{year}.pdf";

                PdfWriter writer = new PdfWriter(location);
            
                PdfDocument pdf = new PdfDocument(writer);
                Document document = new Document(pdf);

                Paragraph header = new Paragraph($"Rezerwacje auli w {year} roku").SetTextAlignment(TextAlignment.CENTER).SetFontSize(20);
                document.Add(header);

                LineSeparator line = new LineSeparator(new SolidLine());
                document.Add(line);

                Table tab = new Table(12);
                Cell cell1 = new Cell(1, 1).SetBackgroundColor(ColorConstants.GRAY).SetTextAlignment(TextAlignment.CENTER).Add(new Paragraph("L.p."));
                Cell cell2 = new Cell(1, 1).SetBackgroundColor(ColorConstants.GRAY).SetTextAlignment(TextAlignment.CENTER).Add(new Paragraph("Data"));
                Cell cell3 = new Cell(1, 1).SetBackgroundColor(ColorConstants.GRAY).SetTextAlignment(TextAlignment.CENTER).Add(new Paragraph("Nr lekcji"));
                Cell cell4 = new Cell(1, 1).SetBackgroundColor(ColorConstants.GRAY).SetTextAlignment(TextAlignment.CENTER).Add(new Paragraph("Czas lekcji"));
                Cell cell5 = new Cell(1, 1).SetBackgroundColor(ColorConstants.GRAY).SetTextAlignment(TextAlignment.CENTER).Add(new Paragraph("Rezerwujący"));
                Cell cell6 = new Cell(1, 1).SetBackgroundColor(ColorConstants.GRAY).SetTextAlignment(TextAlignment.CENTER).Add(new Paragraph("Temat"));
                Cell cell7 = new Cell(1, 1).SetBackgroundColor(ColorConstants.GRAY).SetTextAlignment(TextAlignment.CENTER).Add(new Paragraph("Szczegóły"));
                Cell cell8 = new Cell(1, 1).SetBackgroundColor(ColorConstants.GRAY).SetTextAlignment(TextAlignment.CENTER).Add(new Paragraph("Dodatkowe wyposażenie"));
            
                tab.AddCell(cell1);
                tab.AddCell(cell2);
                tab.AddCell(cell3);
                tab.AddCell(cell4);
                tab.AddCell(cell5);
                tab.AddCell(cell6);
                tab.AddCell(cell7);
                tab.AddCell(cell8);

                for (int i =0; i < 3; i++)
                {
                    Cell tab1 = new Cell(1, 1).SetTextAlignment(TextAlignment.CENTER).Add(new Paragraph($"{i+1}"));
                    Cell tab2 = new Cell(1, 1).SetTextAlignment(TextAlignment.CENTER).Add(new Paragraph("2023-11-23"));
                    Cell tab3 = new Cell(1, 1).SetTextAlignment(TextAlignment.CENTER).Add(new Paragraph("6"));
                    Cell tab4 = new Cell(1, 1).SetTextAlignment(TextAlignment.CENTER).Add(new Paragraph("12:30 - 13:15"));
                    Cell tab5 = new Cell(1, 1).SetTextAlignment(TextAlignment.CENTER).Add(new Paragraph("Jan Testowy"));
                    Cell tab6 = new Cell(1, 1).SetTextAlignment(TextAlignment.CENTER).Add(new Paragraph("Próba PDF"));
                    Cell tab7 = new Cell(1, 1).SetTextAlignment(TextAlignment.CENTER).Add(new Paragraph("Znowu coś testuje :)"));
                    Cell tab8 = new Cell(1, 1).SetTextAlignment(TextAlignment.CENTER).Add(new Paragraph("nic dodatkowego nie chce"));

                    tab.AddCell(tab1);
                    tab.AddCell(tab2);
                    tab.AddCell(tab3);
                    tab.AddCell(tab4);
                    tab.AddCell(tab5);
                    tab.AddCell(tab6);
                    tab.AddCell(tab7);
                    tab.AddCell(tab8);
                }
                document.Add(tab);
                document.Close();
            }
            catch (Exception e)
            {
                throw e;
            }*/
        }
    }
}
