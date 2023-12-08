namespace PDForgeAPI.Utility
{
    public static class Placeholders
    {
        public static string LoremIpsum = "Lorem ipsum dolor sit amet, consectetur adipiscing elit. Duis sed dui et sapien egestas consequat. Nulla facilisi. Phasellus at risus est. Morbi vestibulum, libero eu maximus rhoncus, arcu libero varius nibh, quis feugiat lorem nulla non libero. Aenean magna justo, congue at ultrices nec, tempus vel nulla. Suspendisse pulvinar placerat feugiat. Aliquam egestas cursus odio, non sollicitudin nibh. Morbi imperdiet mollis mattis. Morbi velit dolor, egestas nec neque vel, accumsan tincidunt orci. In odio mi, aliquet id magna eu, gravida dapibus nunc. ";

        /*
         * Placeholder not working, fix in sprint 3
         * 
        public static SKImage Image = ImageLoader.LoadImageFromFilePath(GenerateUrl());

        private static string GenerateUrl()
        {
            string filePath;
            var directory = Path.GetDirectoryName(Assembly.GetExecutingAssembly().CodeBase);
            directory = directory.Replace("/", @"\");

            directory = directory.Replace(@"file:\", string.Empty);
            
            var directoryOffimageFolder = directory.Replace(@"\bin\Debug\net7.0", string.Empty);

            directoryOffimageFolder += ("\\Usecase afbeelding toevoegen\\images\\PDForge.png");
            filePath = directoryOffimageFolder.Replace(@"\", "/"); // change later
            filePath = '/' + filePath;
            return filePath;
        }
        */
    }
}

