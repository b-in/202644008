using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Xml;
using System.Globalization;
using System.Text.RegularExpressions;

namespace WeatherAppWPF
{
    class Program
    {
        [STAThread]
        static void Main()
        {
            Application app = new Application();
            
            string xaml = @"
<Window xmlns=""http://schemas.microsoft.com/winfx/2006/xaml/presentation""
        xmlns:x=""http://schemas.microsoft.com/winfx/2006/xaml""
        Title=""스마트 날씨"" Width=""380"" Height=""680"" 
        WindowStyle=""None"" AllowsTransparency=""True"" Background=""Transparent""
        WindowStartupLocation=""CenterScreen"">
    <Border CornerRadius=""40"" ClipToBounds=""True"">
        <Border.Background>
            <LinearGradientBrush StartPoint=""0.5,0"" EndPoint=""0.5,1"">
                <GradientStop Color=""#0A1128"" Offset=""0.0"" />
                <GradientStop Color=""#1A2A6C"" Offset=""0.5"" />
                <GradientStop Color=""#3A508C"" Offset=""1.0"" />
            </LinearGradientBrush>
        </Border.Background>
        
        <Grid>
            <!-- Mesh Gradient floating shapes -->
            <Ellipse Width=""350"" Height=""350"" Fill=""#406B8FFF"" HorizontalAlignment=""Left"" VerticalAlignment=""Top"" Margin=""-100,-150,0,0"">
                <Ellipse.Effect><BlurEffect Radius=""80""/></Ellipse.Effect>
            </Ellipse>
            <Ellipse Width=""250"" Height=""250"" Fill=""#30B58FF0"" HorizontalAlignment=""Right"" VerticalAlignment=""Center"" Margin=""0,50,-100,0"">
                <Ellipse.Effect><BlurEffect Radius=""70""/></Ellipse.Effect>
            </Ellipse>

            <!-- Top Control Bar Layer -->
            <Grid VerticalAlignment=""Top"" Margin=""20,25,20,0"" Panel.ZIndex=""10"">
                <Button Name=""RefreshBtn"" HorizontalAlignment=""Left"" Width=""40"" Height=""40"" Cursor=""Hand"" ToolTip=""새로고침"">
                    <Button.Template>
                        <ControlTemplate TargetType=""Button"">
                            <Border CornerRadius=""10"" Background=""Transparent"" Name=""Bg"">
                                <TextBlock Text=""↻"" Foreground=""White"" FontSize=""22"" HorizontalAlignment=""Center"" VerticalAlignment=""Center"" Margin=""0,-3,0,0""/>
                            </Border>
                            <ControlTemplate.Triggers>
                                <Trigger Property=""IsMouseOver"" Value=""True"">
                                    <Setter TargetName=""Bg"" Property=""Background"" Value=""#20FFFFFF""/>
                                </Trigger>
                            </ControlTemplate.Triggers>
                        </ControlTemplate>
                    </Button.Template>
                </Button>
                
                <Button Name=""CloseBtn"" HorizontalAlignment=""Right"" Width=""40"" Height=""40"" Cursor=""Hand"" ToolTip=""닫기"">
                    <Button.Template>
                        <ControlTemplate TargetType=""Button"">
                            <Border CornerRadius=""10"" Background=""Transparent"" Name=""Bg"">
                                <TextBlock Text=""✕"" Foreground=""White"" FontSize=""16"" HorizontalAlignment=""Center"" VerticalAlignment=""Center""/>
                            </Border>
                            <ControlTemplate.Triggers>
                                <Trigger Property=""IsMouseOver"" Value=""True"">
                                    <Setter TargetName=""Bg"" Property=""Background"" Value=""#40FF3B30""/>
                                </Trigger>
                            </ControlTemplate.Triggers>
                        </ControlTemplate>
                    </Button.Template>
                </Button>
            </Grid>

            <!-- Main Content Container -->
            <Border Margin=""25,85,25,45"" CornerRadius=""30"" Background=""#15FFFFFF"" BorderThickness=""1.5"">
                <Border.BorderBrush>
                    <LinearGradientBrush StartPoint=""0,0"" EndPoint=""1,1"">
                        <GradientStop Color=""#70FFFFFF"" Offset=""0""/>
                        <GradientStop Color=""#05FFFFFF"" Offset=""1""/>
                    </LinearGradientBrush>
                </Border.BorderBrush>
                <Border.Effect>
                    <DropShadowEffect BlurRadius=""40"" ShadowDepth=""10"" Opacity=""0.4"" Color=""Black""/>
                </Border.Effect>
                
                <Grid>
                    <Grid.RowDefinitions>
                        <RowDefinition Height=""Auto""/>
                        <RowDefinition Height=""Auto""/>
                        <RowDefinition Height=""Auto""/>
                        <RowDefinition Height=""Auto""/>
                        <RowDefinition Height=""*""/>
                    </Grid.RowDefinitions>
                    
                    <StackPanel Grid.Row=""0"" Margin=""0,35,0,0"" HorizontalAlignment=""Center"">
                        <TextBlock Text=""인천 용현동"" Foreground=""White"" FontSize=""24"" FontWeight=""Bold"" FontFamily=""Malgun Gothic"" HorizontalAlignment=""Center"">
                            <TextBlock.Effect><DropShadowEffect BlurRadius=""5"" ShadowDepth=""2"" Opacity=""0.5"" Color=""Black""/></TextBlock.Effect>
                        </TextBlock>
                    </StackPanel>
                    
                    <TextBlock Name=""TempText"" Grid.Row=""1"" Text=""--°"" Foreground=""White"" FontSize=""95"" FontWeight=""UltraLight"" FontFamily=""Segoe UI"" HorizontalAlignment=""Center"" Margin=""0,10,0,0"">
                        <TextBlock.Effect>
                            <DropShadowEffect BlurRadius=""20"" ShadowDepth=""3"" Opacity=""0.3"" Color=""Black""/>
                        </TextBlock.Effect>
                    </TextBlock>
                    
                    <TextBlock Name=""StatusText"" Grid.Row=""2"" Text=""업데이트 중..."" Foreground=""#D0FFFFFF"" FontSize=""17"" FontFamily=""Malgun Gothic"" FontWeight=""Medium"" HorizontalAlignment=""Center"" Margin=""0,0,0,30"">
                        <TextBlock.Effect><DropShadowEffect BlurRadius=""5"" ShadowDepth=""1"" Opacity=""0.5"" Color=""Black""/></TextBlock.Effect>
                    </TextBlock>
                    
                    <Border Grid.Row=""3"" Height=""1"" Background=""#20FFFFFF"" Margin=""30,0,30,0"" VerticalAlignment=""Top""/>
                    
                    <StackPanel Grid.Row=""4"" Margin=""30,30,30,30"">
                        <StackPanel Orientation=""Horizontal"" Margin=""0,0,0,15"">
                            <TextBlock Text=""👗 추천 스타일링"" Foreground=""White"" FontSize=""16"" FontWeight=""Bold"" FontFamily=""Malgun Gothic""/>
                        </StackPanel>
                        <Border Background=""#15000000"" CornerRadius=""15"" Padding=""15"">
                            <TextBlock Name=""RecommendText"" Text=""분석 중입니다..."" Foreground=""#F0FFFFFF"" FontSize=""14.5"" FontFamily=""Malgun Gothic"" TextWrapping=""Wrap"" LineHeight=""26""/>
                        </Border>
                    </StackPanel>
                </Grid>
            </Border>
        </Grid>
    </Border>
</Window>";

            StringReader stringReader = new StringReader(xaml);
            XmlReader xmlReader = XmlReader.Create(stringReader);
            Window window = (Window)XamlReader.Load(xmlReader);

            // Click anywhere on window background to drag move
            window.MouseLeftButtonDown += (s, e) => window.DragMove();

            TextBlock tempText = (TextBlock)window.FindName("TempText");
            TextBlock statusText = (TextBlock)window.FindName("StatusText");
            TextBlock recommendText = (TextBlock)window.FindName("RecommendText");
            Button closeBtn = (Button)window.FindName("CloseBtn");
            Button refreshBtn = (Button)window.FindName("RefreshBtn");

            closeBtn.Click += (s, e) => window.Close();
            
            refreshBtn.Click += async (s, e) => {
                tempText.Text = "--°";
                statusText.Text = "업데이트 중...";
                recommendText.Text = "새로운 날씨 정보를 파싱하고 있습니다...";
                await UpdateWeather(tempText, statusText, recommendText);
            };

            window.Loaded += async (s, e) => {
                await UpdateWeather(tempText, statusText, recommendText);
            };

            app.Run(window);
        }

        static async Task UpdateWeather(TextBlock tempText, TextBlock statusText, TextBlock recommendText)
        {
            try
            {
                ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36");
                    string url = "https://search.naver.com/search.naver?query=미추홀구+용현동+날씨";
                    string html = await client.GetStringAsync(url);
                    
                    Match tempMatch = Regex.Match(html, @"현재 온도</span>\s*(-?[\d\.]+)\s*<");
                    Match statusMatch = Regex.Match(html, @"<span class=""weather before_slash"">(.*?)</span>");

                    if (tempMatch.Success)
                    {
                        string tempStr = tempMatch.Groups[1].Value;
                        double temp;
                        if (double.TryParse(tempStr, NumberStyles.Float, CultureInfo.InvariantCulture, out temp))
                        {
                            string status = statusMatch.Success ? statusMatch.Groups[1].Value : "맑음";
                            tempText.Text = string.Format("{0}°", temp);
                            statusText.Text = string.Format("네이버 실시간 검색 완료 ({0})", status);
                            recommendText.Text = GetRecommendation(temp);
                            return;
                        }
                    }
                    tempText.Text = "N/A";
                    statusText.Text = "네이버 검색 결과 파싱 실패";
                }
            }
            catch (Exception)
            {
                statusText.Text = "네트워크 연결 실패";
            }
        }

        static string GetRecommendation(double temp)
        {
            if (temp >= 28) return "더운 날씨입니다.\n민소매, 반팔, 반바지나 원피스를 추천합니다.";
            if (temp >= 23) return "포근하지만 햇볕에선 덥습니다.\n얇은 셔츠나 얇은 긴팔, 가벼운 바지가 좋습니다.";
            if (temp >= 20) return "전형적인 선선한 날씨입니다.\n얇은 가디건이나 긴팔 티셔츠를 챙기세요.";
            if (temp >= 17) return "조금 쌀쌀하게 느껴집니다.\n얇은 니트나 맨투맨이 편안할 것입니다.";
            if (temp >= 12) return "옷차림에 신경써야 하는 쌀쌀함입니다.\n자켓이나 야상, 따뜻한 바지를 곁들이세요.";
            if (temp >= 9) return "찬바람이 어느정도 붑니다.\n트렌치코트, 니트, 기모바지를 입으세요.";
            if (temp >= 5) return "겨울 날씨에 거의 가깝습니다.\n코트나 가죽자켓, 히트텍을 꼭 챙기세요.";
            return "매우 춥습니다.\n두꺼운 패딩은 필수이며 보온에 각별히 신경 쓰세요.";
        }
    }
}
