using InterviewReview.Domain.Entities;

namespace InterviewReview.Domain.Services;

// ISSUE: God class / long method / deep nesting / magic numbers / duplicated logic.
// Pricing, discounting, tax, shipping and validation are all crammed into one method
// with no separation of concerns and no unit-testable seams.
public class OrderProcessor
{
    public string ProcessOrder(Order order)
    {
        // ISSUE: swallows nothing yet, but mixes validation, calculation and side effects.
        if (order != null)
        {
            if (order.Items != null && order.Items.Count > 0)
            {
                double total = 0;
                foreach (var item in order.Items)
                {
                    if (item.Quantity > 0)
                    {
                        if (item.UnitPrice >= 0)
                        {
                            double line = item.UnitPrice * item.Quantity;
                            // ISSUE: magic numbers everywhere — bulk discount thresholds.
                            if (item.Quantity > 10)
                            {
                                line = line * 0.9;
                            }
                            else if (item.Quantity > 5)
                            {
                                line = line * 0.95;
                            }
                            total = total + line;
                        }
                        else
                        {
                            // ISSUE: control flow via magic string return codes.
                            return "ERROR_PRICE";
                        }
                    }
                    else
                    {
                        return "ERROR_QTY";
                    }
                }

                // ISSUE: VIP discount duplicated logic and magic numbers.
                if (order.Customer != null && order.Customer.IsVip)
                {
                    total = total * 0.9;
                    order.Discount = order.Discount + 10;
                }

                // ISSUE: hardcoded tax rate and shipping thresholds.
                double tax = total * 0.20;
                double shipping = 0;
                if (total < 50)
                {
                    shipping = 4.99;
                }
                else
                {
                    shipping = 0;
                }

                order.Total = total + tax + shipping;
                order.Status = "Processed";
                return "OK";
            }
            else
            {
                return "ERROR_EMPTY";
            }
        }
        else
        {
            return "ERROR_NULL";
        }
    }
}
