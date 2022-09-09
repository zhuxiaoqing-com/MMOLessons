//------------------------------------------------------------
// Game Framework
// Copyright © 2013-2021 Jiang Yin. All rights reserved.
// Homepage: https://gameframework.cn/
// Feedback: mailto:ellan@gameframework.cn
//------------------------------------------------------------

namespace GameFramework
{
    using System;
    public static partial class Utils
    {
        /// <summary>
        /// 字符相关的实用函数。
        /// </summary>
        public static partial class Text
        {
            /// <summary>
            /// 1参,获取格式化字符串。
            /// </summary>
            public static string Format<T>(string format, T arg)
            {
                if (format == null)
                {
                    Console.Error.WriteLine("Format is invalid.");
                }
                return string.Format(format, arg);
            }

            /// <summary>
            /// 2参,获取格式化字符串。
            /// </summary>
            public static string Format<T1, T2>(string format, T1 arg1, T2 arg2)
            {
                if (format == null)
                {
                    Console.Error.WriteLine("Format is invalid.");
                }
                return string.Format(format, arg1, arg2);
            }

            /// <summary>
            /// 3参,获取格式化字符串。
            /// </summary>
            public static string Format<T1, T2, T3>(string format, T1 arg1, T2 arg2, T3 arg3)
            {
                if (format == null)
                {
                    Console.Error.WriteLine("Format is invalid.");
                }
                return string.Format(format, arg1, arg2, arg3);
            }

            /// <summary>
            /// 4参,获取格式化字符串。
            /// </summary>
            public static string Format<T1, T2, T3, T4>(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
            {
                if (format == null)
                {
                    Console.Error.WriteLine("Format is invalid.");
                }
                return string.Format(format, arg1, arg2, arg3, arg4);
            }
        }
    }
}
