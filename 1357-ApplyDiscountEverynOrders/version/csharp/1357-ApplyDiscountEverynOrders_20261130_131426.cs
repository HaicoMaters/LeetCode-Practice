// Last updated: 30/11/2026, 13:14:26
1public class Cashier {
2    private int n;
3    private int discount;
4    private int customerId;
5    private Dictionary<int, int> price;
6
7
8    public Cashier(int n, int discount, int[] products, int[] prices) {
9        this.n = n;
10        this.discount = discount;
11        this.customerId = 0;
12        this.price = new Dictionary<int, int>();
13
14        for (int i = 0; i < products.Length; i++)
15        {
16            price[products[i]] = prices[i];
17        }
18    }
19    
20    public double GetBill(int[] product, int[] amount) {
21        customerId++;
22        double total = 0.0;
23
24        for (int i = 0; i < product.Length; i++)
25        {
26            total += price[product[i]] * amount[i];
27        }  
28
29        if (customerId == n)
30        {
31            customerId = 0;
32            total -= total * discount / 100.0;
33        }
34
35        return total;
36    }
37}
38
39/**
40 * Your Cashier object will be instantiated and called as such:
41 * Cashier obj = new Cashier(n, discount, products, prices);
42 * double param_1 = obj.GetBill(product,amount);
43 */