using LedBoardControl;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace LBTransmitLibrary
{
    public class LedBoardTransmitter : IDisposable
    {
        private int m_nSendType;

        private IntPtr m_pSendParams;

        private LedBoardSettings _settings;

        public LedBoardTransmitter()
        {
            m_pSendParams = IntPtr.Zero;
            _settings = new LedBoardSettings();
        }

        public bool SetSettings(LedBoardSettings settings)
        {
            try
            {
                if (settings == null)
                {
                    throw new ArgumentNullException("settings");
                }

                _settings = settings;
                if (m_pSendParams != IntPtr.Zero)
                {
                    Marshal.FreeHGlobal(m_pSendParams);
                    m_pSendParams = IntPtr.Zero;
                }

                m_nSendType = ((!settings.UseIP) ? 1 : 0);
                m_pSendParams = Marshal.StringToHGlobalUni(settings.IpOrSerial);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in SetSettings: " + ex.Message);
                return false;
            }
        }

        public int TransmitText(string text1, string text2)
        {
            if (string.IsNullOrWhiteSpace(text1))
            {
                throw new ArgumentNullException("text1");
            }

            if (string.IsNullOrWhiteSpace(text2))
            {
                throw new ArgumentNullException("text2");
            }

            IntPtr zero = IntPtr.Zero;
            if (CSDKExport.Hd_CreateScreen(_settings.Width, _settings.Height, 1, 1, 0, zero, 0) != 0)
            {
                return CSDKExport.Hd_GetSDKLastError();
            }

            int num = CSDKExport.Hd_AddProgram(zero, 0, 0, zero, 0);
            if (num == -1)
            {
                return CSDKExport.Hd_GetSDKLastError();
            }

            int num2 = CSDKExport.Hd_AddArea(num, 0, 0, _settings.Width, 16, zero, 0, 0, zero, 0);
            if (num2 == -1)
            {
                return CSDKExport.Hd_GetSDKLastError();
            }

            int num3 = CSDKExport.Hd_AddArea(num, 0, 16, _settings.Width, 16, zero, 0, 0, zero, 0);
            if (num3 == -1)
            {
                return CSDKExport.Hd_GetSDKLastError();
            }

            IntPtr pText = Marshal.StringToHGlobalUni(text1);
            IntPtr pText2 = Marshal.StringToHGlobalUni(text2);
            IntPtr intPtr = Marshal.StringToHGlobalUni(_settings.FontName);
            int nTextColor = CSDKExport.Hd_GetColor(255, 0, 0);
            int nStyle = 260;
            int nStyle2 = 260;
            int num4 = CSDKExport.Hd_AddSimpleTextAreaItem(num2, pText, nTextColor, 0, nStyle, intPtr, _settings.FontSize, 0, 30, 201, 0, zero, 0);
            int num5 = CSDKExport.Hd_AddSimpleTextAreaItem(num3, pText2, nTextColor, 0, nStyle2, intPtr, _settings.FontSize, 0, 30, 201, 0, zero, 0);
            Marshal.FreeHGlobal(intPtr);
            if (num4 == -1)
            {
                return CSDKExport.Hd_GetSDKLastError();
            }

            if (num5 == -1)
            {
                return CSDKExport.Hd_GetSDKLastError();
            }

            if (CSDKExport.Hd_SendScreen(m_nSendType, m_pSendParams, zero, zero, 0) != 0)
            {
                return CSDKExport.Hd_GetSDKLastError();
            }

            return 0;
        }

        public int TransmitText(string text1)
        {
            if (string.IsNullOrWhiteSpace(text1))
            {
                throw new ArgumentNullException("text1");
            }

            IntPtr zero = IntPtr.Zero;
            if (CSDKExport.Hd_CreateScreen(_settings.Width, _settings.Height, 1, 1, 0, zero, 0) != 0)
            {
                return CSDKExport.Hd_GetSDKLastError();
            }

            int num = CSDKExport.Hd_AddProgram(zero, 0, 0, zero, 0);
            if (num == -1)
            {
                return CSDKExport.Hd_GetSDKLastError();
            }

            int num2 = CSDKExport.Hd_AddArea(num, 0, 0, _settings.Width, 16, zero, 0, 0, zero, 0);
            if (num2 == -1)
            {
                return CSDKExport.Hd_GetSDKLastError();
            }

            IntPtr pText = Marshal.StringToHGlobalUni(text1);
            IntPtr intPtr = Marshal.StringToHGlobalUni(_settings.FontName);
            int nTextColor = CSDKExport.Hd_GetColor(255, 0, 0);
            int nStyle = 264;
            int num3 = CSDKExport.Hd_AddSimpleTextAreaItem(num2, pText, nTextColor, 0, nStyle, intPtr, _settings.FontSize, 0, 300, 201, 0, zero, 0);
            Marshal.FreeHGlobal(intPtr);
            if (num3 == -1)
            {
                return CSDKExport.Hd_GetSDKLastError();
            }

            if (CSDKExport.Hd_SendScreen(m_nSendType, m_pSendParams, zero, zero, 0) != 0)
            {
                return CSDKExport.Hd_GetSDKLastError();
            }

            return 0;
        }

        public void Dispose()
        {
            if (m_pSendParams != IntPtr.Zero)
            {
                Marshal.FreeHGlobal(m_pSendParams);
                m_pSendParams = IntPtr.Zero;
            }
        }
    }

    internal class CSDKExport
    {
        [DllImport("HDSDK.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern int Hd_GetSDKLastError();

        [DllImport("HDSDK.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern int Hd_CreateScreen(int nWidth, int nHeight, int nColor, int nGray, int nCardType, IntPtr pExParamsBuf, int nBufSize);

        [DllImport("HDSDK.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern int Hd_AddProgram(IntPtr pBoderImgPath, int nBorderEffect, int nBorderSpeed, IntPtr pExParamsBuf, int nBufSize);

        [DllImport("HDSDK.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern int Hd_AddArea(int nProgramID, int nX, int nY, int nWidth, int nHeight, IntPtr pBoderImgPath, int nBorderEffect, int nBorderSpeed, IntPtr pExParamsBuf, int nBufSize);

        [DllImport("HDSDK.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern int Hd_AddImageAreaItem(int nAreaID, IntPtr pPaths, int nShowEffect, int nShowSpeed, int nClearType, int nStayTime, IntPtr pExParamsBuf, int nBufSize);

        [DllImport("HDSDK.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern int Hd_AddSimpleTextAreaItem(int nAreaID, IntPtr pText, int nTextColor, int nBackGroupColor, int nStyle, IntPtr pFontName, int nFontHeight, int nShowEffect, int nShowSpeed, int nClearType, int nStayTime, IntPtr pExParamsBuf, int nBufSize);

        [DllImport("HDSDK.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern int Hd_AddTimeAreaItem(int nAreaID, int nShowMode, int bShowDate, int nDateStyle, int bShowWeek, int nWeekStyle, int bShowTime, int nTimeStyle, int nTextColor, IntPtr pFontName, int nFontHeight, int nDiffHour, int nDiffMin, IntPtr pExParamsBuf, int nBufSize);

        [DllImport("HDSDK.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern int Hd_CreateRealtimeArea(int nX, int nY, int nWidth, int nHeight, IntPtr pImgPath, int nUseRealTime, int bOnlyShowRealtimeArea, int bSave, int nLivetime, IntPtr pExParamsBuf, int nBufSize);

        [DllImport("HDSDK.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern int Hd_SendCommand(int nSendType, IntPtr pStrParams, int nCommandType, IntPtr pConText, int nTextLen, IntPtr pDeviceGUID, IntPtr pOutConText, ref int pOutConTextLen, IntPtr pExParamsBuf, int nBufSize);

        [DllImport("HDSDK.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern int Hd_SendScreen(int nSendType, IntPtr pStrParams, IntPtr pDeviceGUID, IntPtr pExParamsBuf, int nBufSize);

        [DllImport("HDSDK.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern int Hd_SendRealTimeArea(int nSendType, IntPtr pStrParams, IntPtr pDeviceGUID, IntPtr pExParamsBuf, int nBufSize);

        [DllImport("HDSDK.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern int Hd_GetColor(int r, int g, int b);

        [DllImport("HDSDK.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern int Hd_SaveScreen(IntPtr pDirPath);

        [DllImport("HDSDK.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern int Cmd_GetBaudRate(int nPort, ref int pBaudRate, IntPtr pDeviceGUID);

        [DllImport("HDSDK.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern int Cmd_SetBaudRate(int nPort, int nSrcBaudRate, int nDestBaudRate, IntPtr pDeviceGUID);

        [DllImport("HDSDK.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern int Cmd_IsCardOnline(int nSendType, IntPtr pStrParams, IntPtr pDeviceGUID);

        [DllImport("HDSDK.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern int Cmd_ClearScreen(int nSendType, IntPtr pStrParams, IntPtr pDeviceGUID);

        [DllImport("HDSDK.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern int Cmd_RestartCard(int nSendType, IntPtr pStrParams, IntPtr pDeviceGUID);

        [DllImport("HDSDK.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern int Cmd_TestScreen(int nSendType, IntPtr pStrParams, int nStyle, IntPtr pDeviceGUID);

        [DllImport("HDSDK.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern int Cmd_AdjustTime(int nSendType, IntPtr pStrParams, IntPtr pDeviceGUID);

        [DllImport("HDSDK.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern int Cmd_SetLuminance(int nSendType, IntPtr pStrParams, int nLuminance, IntPtr pDeviceGUID);

        [DllImport("HDSDK.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern int Cmd_ScreenCtrl(int nSendType, IntPtr pStrParams, int nCtrlCode, IntPtr pDeviceGUID);

        [DllImport("HDSDK.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern int Cmd_TimeSwitch(int nSendType, IntPtr pStrParams, int nUse, int nBootuUpTime, int nShutDownTime, IntPtr pDeviceGUID);

        [DllImport("HDSDK.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern int Cmd_SwitchProgram(int nSendType, IntPtr pStrParams, int nProgramIndex, IntPtr pDeviceGUID);

        [DllImport("HDSDK.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern int Cmd_SetIP(IntPtr pSrcIP, IntPtr pDestIP, IntPtr pDestMask, IntPtr pDestGateway, IntPtr pDeviceGUID);

        [DllImport("HDSDK.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern int Hd_Rt_SendScreen(int nSendType, IntPtr pStrParams, IntPtr pDeviceGUID, IntPtr pExParamsBuf, int nBufSize);

        [DllImport("HDSDK.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern int Hd_Rt_AddRealAreaToScreen(int nX, int nY, int nWidth, int nHeight, int nMaxPageCount);

        [DllImport("HDSDK.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern int Hd_Rt_SendRealTimeText(int nSendType, IntPtr pStrParams, int nRealTimeAreaIndex, int nMaxPage, int nColor, int nGray, int nX, int nY, int nWidth, int nHeight, IntPtr pText, int nTextColor, int nBackGroupColor, int nStyle, IntPtr pFontName, int nFontHeight, int nShowEffect, int nShowSpeed, int nStayTime, int nLiveTime, int bSaveToFlash, IntPtr pDeviceGUID);

        [DllImport("HDSDK.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern int Hd_Rt_SendRealTimeImage(int nSendType, IntPtr pStrParams, int nRealTimeAreaIndex, int nMaxPage, int nColor, int nGray, int nX, int nY, int nWidth, int nHeight, IntPtr pPaths, int nShowEffect, int nShowSpeed, int nStayTime, int nLiveTime, int bSaveToFlash, IntPtr pDeviceGUID);

        [DllImport("HDSDK.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern int Hd_SetScreenParam(int bUseTimerSwitch, int nBootuUpTime, int nShutDownTime, int nBrightnessMode, int nCustomBrightValue);

        [DllImport("HDSDK.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern int Hd_SetProgramParam(int nProgramID, int nPlayMode, int nPlayLength, IntPtr pBorderPath, int nBordernSpeed, int nBordernEffect, int nWeekPlayFlag, int nSpecifedTimeEnabled, int nTimeStart, int nTimeEnd, int nSpecifedDateEnabled, int nDateStart, int nDateEnd);

        [DllImport("HDSDK.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern int Hd_AddChineseCalendarAreaItem(int nAreaID, int nLanguage, int nShowType, int bShowHeavenly, int nHeavenlyColor, int bShowCalendar, int nCalendarColor, int bShowSolarTerms, int nSolarTermsColor, int bShowFestival, IntPtr pFontName, int nFontHeight, IntPtr pExParamsBuf, int nBufSize);

        [DllImport("HDSDK.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern int Hd_AddTempAndHumiAreaItem(int nAreaID, int nSensorType, int bUseTemperature, IntPtr pTemperatureText, int nTemperatureTextColor, int nTemperatureX, int nTemperatureY, int nTemperatureUnit, int nTemperatureUnitColor, int nTemperatureOffset, int nTemperatureValueColor, int bUseHumidity, IntPtr pHumidityText, int nHumidityTextColor, int nHumidityX, int nHumidityY, int nHumidityUnit, int nHumidityUnitColor, int nHumidityOffset, int nHumidityValueColor, IntPtr pFontName, int nFontHeight, IntPtr pExParamsBuf, int nBufSize);

        [DllImport("HDSDK.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern int Hd_AddCountAreaItem(int nAreaID, int nCountMode, int nShowMode, int nAlignment, int nYear, int nMonth, int nDay, int nHour, int nMinute, int nSecond, int nValueColor, int nUnitColor, int bShowDay, int bShowHour, int bShowMinute, int bShowSecond, int bShowMS, int bAddUp, int bCycletiming, int nX, int nY, IntPtr pFontName, int nFontHeight, IntPtr pExParamsBuf, int nBufSize);

        [DllImport("HDSDK.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern int Hd_AddDigitAreaItem(int nAreaID, int nInitialState, int nAlignment, int nMin, int nMinDecimalValue, int nMax, int nMaxDecimalValue, int nDecimalDigit, int nColor, int nTransitionTreshold, int nTransitionTresholdDecimalValue, int bUseMinImage, IntPtr pMinImagePath, int bUseMaxImage, IntPtr pMaxImagePath, int bSaveDigit, int nX, int nY, IntPtr pFontName, int nFontHeight, IntPtr pExParamsBuf, int nBufSize);

        [DllImport("HDSDK.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern int Cmd_ClearRealtimeArea(int nSendType, IntPtr pStrParams, IntPtr pDeviceGUID);

        [DllImport("HDSDK.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern int Cmd_SetDigitState(int nSendType, IntPtr pStrParams, int nAreaIndex, int nCmdType, int nValue, int nDecimaValue, IntPtr pDeviceGUID);

        [DllImport("HDSDK.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern int Cmd_SetCountState(int nSendType, IntPtr pStrParams, int nAreaIndex, int nCmdType, IntPtr pDeviceGUID);
    }
}
