class piramid{
	public static void main(String args[]){
		for (int a=1; a<=5; a++){
			for (int b=1; b<=6; b++){
				if(b==6 || a==5 || b==1 || a==1){
					System.out.print("*");
				}
			}
			System.out.println();
		}
		
	} 
}