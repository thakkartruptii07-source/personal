class MaximumThree {
    public static void main(String args[]) {

        

        int max1 = Integer.MIN_VALUE;
        int max2 = Integer.MIN_VALUE;
        int max3 = Integer.MIN_VALUE;

        System.out.println("Enter numbers:");

        for (int i=1; i<=10; i++) {
            
			int num =150;
			int num1 =90;
			int num2 =10;

            if (num > max1) {
                max3 = max2;
                max2 = max1;
                max1 = num;
            }
            else if (num1 > max2) {
                max3 = max2;
                max2 = num1;
            }
            else if (num2 > max3) {
                max3 = num2;
            }
        }

        System.out.println("Maximum 1 = " + max1);
        System.out.println("Maximum 2 = " + max2);
        System.out.println("Maximum 3 = " + max3);

        
    }
}
