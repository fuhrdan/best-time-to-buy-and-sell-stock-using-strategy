//*****************************************************************************
//** 3652. Best Time to Buy and Sell Stock using Strategy           leetcode **
//*****************************************************************************
//** Prices rise and fall where choices are made,                            **
//** Buy, hold, or sell in a ledger of trade.                                **
//** Shift one small window, let forced sells ignite,                        **
//** Prefixes whisper the path to max profit in sight.                       **
//*****************************************************************************

long long maxProfit(int* prices, int pricesSize, int* strategy, int strategySize, int k) {
    int n = pricesSize;
    int i;

    long long* prefixarr = (long long*)malloc((n + 1) * sizeof(long long));
    long long* prefixsell = (long long*)malloc((n + 1) * sizeof(long long));

    prefixarr[0] = 0;
    prefixsell[0] = 0;

    for (i = 0; i < n; i++)
    {
        prefixarr[i + 1] = prefixarr[i] + (long long)prices[i] * strategy[i];
        prefixsell[i + 1] = prefixsell[i] + prices[i];
    }

    long long max = prefixarr[n];

    for (i = k - 1; i < n; i++)
    {
        long long leftsum;
        long long ksum;
        long long rightsum;

        leftsum = prefixarr[i - k + 1];
        rightsum = prefixarr[n] - prefixarr[i + 1];
        ksum = prefixsell[i + 1] - prefixsell[(i + 1) - (k / 2)];

        long long curr = leftsum + ksum + rightsum;
        if (curr > max)
        {
            max = curr;
        }
    }

    free(prefixarr);
    free(prefixsell);

    return max;
}