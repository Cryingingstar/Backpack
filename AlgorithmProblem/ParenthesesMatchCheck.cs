using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test
{
    internal class ParenthesesMatchCheck
    {
        public static bool Run(string str)
        {
            Stack<char> stack = new Stack<char>();

            for(int i=0;i<str.Length; ++i)
            {
                if (str[i]=='('|| str[i] == '[' || str[i] == '{')
                {
                    stack.Push(str[i]);
                }
                else if (str[i] == ')' || str[i] == ']' || str[i] == '}')
                {
                    if(str[i] == ')')
                    {
                        if (stack.Count == 0)
                        {
                            return false;
                        }

                        if (stack.Peek() == '(')
                        {
                            stack.Pop();
                        }
                        else
                        {
                            return false;
                        }
                    }
                    else if(str[i] == ']')
                    {
                        if (stack.Count == 0)
                        {
                            return false;
                        }

                        if (stack.Peek() == '[')
                        {
                            stack.Pop();
                        }
                        else
                        {
                            return false;
                        }
                    }
                    else
                    {
                        if (stack.Count == 0)
                        {
                            return false;
                        }

                        if (stack.Peek() == '{')
                        {
                            stack.Pop();
                        }
                        else
                        {
                            return false;
                        }
                    }
                }
            }

            if(stack.Count == 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
