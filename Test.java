public class Test {
    public int add(int a, int b) {
        return a + b;
    }
    
    public int sub(int a, int b) {
        return a - b;
    }

    public int arrayTest() {
        int[] array = {0, 1, 2, 3, 4, 5};

        int count = 0;

        for (int i = 0; i < array.length; i++) {
            count += array[i];
        }
        return count;
    }
}