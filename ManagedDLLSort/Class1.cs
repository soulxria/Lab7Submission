using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;



namespace ManagedDLLSort
{
    public class ManagedDLLSort: MonoBehaviour
    {
        [Header ("Require a script called FunctionTimer")]
        public FunctionTimer functionTimer;

        void SortFunction()
        {
            //implying that the array is already created and RESHUFFLED elsewhere in FunctionTimer
            ArrayList.Sort(functionTimer.numList);
        }
        }
}
