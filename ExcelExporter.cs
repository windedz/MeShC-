using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Text;

namespace MeSh_;

public class ExcelExporter : IExporter
{
    public void Export(Teacher[] teachers)
    {
        ExcelPackage.License.SetNonCommercialPersonal("Petuh");
        ExcelPackage package = new ExcelPackage("teachers.xlsx");
        ExcelWorksheet ws = package.Workbook.Worksheets["Teachers"];

        for(int i = 0; i < teachers.Length; i++)
        {
            ws.Cells[i+1, 1].Value = teachers[i].Name;
            
            ws.Cells[i+1, 3].Value = teachers[i].Med1Next;
            ws.Cells[i+1, 4].Value = teachers[i].Med2Next;
            ws.Cells[i+1, 5].Value = teachers[i].Med3Next;

            ws.Cells[i+1, 7].Value = teachers[i].Med1Last;
            ws.Cells[i+1, 8].Value = teachers[i].Med2Last;
            ws.Cells[i+1, 9].Value = teachers[i].Med3Last;
        }

        package.Save();
    }

    public Teacher[] Import()
    {
        ExcelPackage.License.SetNonCommercialPersonal("Petuh");

        FileInfo file = new FileInfo("teachers.xlsx");
        List<Teacher> teachers = new();

        using (ExcelPackage package = new ExcelPackage(file))
        {
            ExcelWorksheet ws = package.Workbook.Worksheets["Teachers"];
            int row = 1;

            while (ws.Cells[row, 1].Value != null)
            {
                string name = ws.Cells[row, 1].GetValue<string>();

                DateTime med1Next = ws.Cells[row, 3].GetValue<DateTime>();
                DateTime med2Next = ws.Cells[row, 4].GetValue<DateTime>();
                DateTime med3Next = ws.Cells[row, 5].GetValue<DateTime>();

                DateTime med1Last = ws.Cells[row, 7].GetValue<DateTime>();
                DateTime med2Last = ws.Cells[row, 8].GetValue<DateTime>();
                DateTime med3Last = ws.Cells[row, 9].GetValue<DateTime>();

                teachers.Add(new Teacher(
                    name,
                    med1Next, med2Next, med3Next,
                    med1Last, med2Last, med3Last
                ));

                row++;
            }
        }

        return teachers.ToArray();
    }
}
