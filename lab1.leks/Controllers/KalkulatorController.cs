using System.Web.Mvc;
using lab1.leks.Models;

namespace lab1.leks.Controllers
{
    public class KalkulatorController : Controller
    {
        public ActionResult Index()
        {
            ViewBag.ExpectedResult = 42.5f;
            return View(new kalkulator());
        }

        [HttpPost]
        public ActionResult Index(kalkulator model, string buttonAction)
        {
            ViewBag.ExpectedResult = 42.5f;

            if (buttonAction == "Clear")
            {
                model.Operand1 = 0;
                model.Operand2 = 0;
                model.Operation = null;
                model.Result = 0;
                ModelState.Clear();
                return View(model);
            }

            if (!ModelState.IsValid)
                return View(model);

            switch (model.Operation)
            {
                case "+": model.Result = model.Operand1 + model.Operand2; break;
                case "-": model.Result = model.Operand1 - model.Operand2; break;
                case "*": model.Result = model.Operand1 * model.Operand2; break;
                case "/":
                    if (model.Operand2 != 0)
                        model.Result = (float)model.Operand1 / model.Operand2;
                    else
                        ModelState.AddModelError("", "Деление на ноль");
                    break;
            }

            return View(model);
        }

        public ActionResult OperationDetails(string operand1, string operand2, string operation, string result)
        {
            string expression = $"{operand1} {operation} {operand2} = {result}";

            string wordOp = "";
            switch (operation)
            {
                case "+":
                    wordOp = "плюс";
                    break;
                case "-":
                    wordOp = "минус";
                    break;
                case "*":
                    wordOp = "умножить на";
                    break;
                case "/":
                    wordOp = "разделить на";
                    break;
                default:
                    wordOp = operation;
                    break;
            }

            int idx = expression.IndexOf(operation);
            if (idx >= 0)
            {
                expression = expression.Remove(idx, operation.Length);
                expression = expression.Insert(idx, wordOp);
            }

            ViewBag.ProcessedExpression = expression;
            return View();
        }
    }
}