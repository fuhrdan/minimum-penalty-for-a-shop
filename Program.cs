//*****************************************************************************
//** 2483. Minimum Penalty for a Shop                               leetcode **
//*****************************************************************************
//** Count the Y’s, the penalty starts high,                                 **
//** Each step shifts balance as hours slip by.                              **
//** When costs fall lowest, we mark the right time,                         **
//** Close the doors early best optimal, precise, sublime.                   **
//*****************************************************************************

int bestClosingTime(char* customers) {
    int curPenalty = 0;
    int minPenalty = 0;
    int earliestHour = 0;
    int len = strlen(customers);

    // Initial penalty: count of 'Y'
    for(int i = 0; i < len; i++)
    {
        if(customers[i] == 'Y')
        {
            curPenalty++;
        }
    }

    minPenalty = curPenalty;

    for(int i = 0; i < len; i++)
    {
        if(customers[i] == 'Y')
        {
            curPenalty--;
        }
        else
        {
            curPenalty++;
        }

        if(curPenalty < minPenalty)
        {
            minPenalty = curPenalty;
            earliestHour = i + 1;
        }
    }

    return earliestHour;
}