var robot1 =new Robot();

robot1.MoveForward();
robot1.GrabObject();

robot1.CaptureImage();
robot1.RecordVideo();

robot1.DetectObstacle();
robot1.MesureDistance();

robot1.Charge();
robot1.GetBatteryLevel();




class Robot
{
    // Arm
    public void MoveForward()
    {
        System.Console.WriteLine("Moving forward using arm logic");
    }

    public void GrabObject()
    {
        System.Console.WriteLine("Grabbing object using arm logic");
    }
    
    //Camera behavior

    public void CaptureImage()
    {
        System.Console.WriteLine("Capturing image using camera logic");
    }

    public void RecordVideo()
    {
        System.Console.WriteLine("Recording video using camera logic");
    }

    //Sensor behavior

    public void DetectObstacle()
    {
        System.Console.WriteLine("Detecting obstacle using sensor logic");
    }

    public void MesureDistance()
    {
        System.Console.WriteLine("Measuring distance using sensor logic");

    }

    //Battery

    public void Charge()
    {
        System.Console.WriteLine("Charging battery");
    }

    public void GetBatteryLevel()
    {
        System.Console.WriteLine("Getting battery level");
    }

}