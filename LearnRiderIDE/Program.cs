using LearnRiderIDE;

var carMarket = Storage.GetFromFile(Constants.CarsJsonFileName);

var menu = new DisplayMenu();
menu.MainMenu(carMarket);