import java.util.Scanner;

public class Main {
    public static void main(String args[]){
        Scanner sc=new Scanner(System.in);
        int opcion=1;
        String continuar;
        do {
            System.out.println("-----INFORMÁTICA Ltda-----");
            System.out.println("Ingrese rut del trabajador: ");
            String rut=sc.nextLine();
            float rutPlanta= Float.parseFloat(rut);
            System.out.println("Ingrese el nombre del trabajador: ");
            String nombre= sc.nextLine();
            System.out.println("Ingrese el sueldo base: ");
            int sueldo= sc.nextInt();
            System.out.println("Ingrese el prestamo: ");
            int prestamo= sc.nextInt();
            System.out.println("Ingrese el monto estudios: ");
            int estudios= sc.nextInt();
            System.out.println("Ingrese horas trabajadas: ");
            int horas= sc.nextInt();
            System.out.println("Ingrese años de servicio: ");
            byte annos=sc.nextByte();

            Trabajador t= new Trabajador(rut,nombre, sueldo, annos );

            BeneficiosEmpresa b = new BeneficiosEmpresa(rut,prestamo,estudios);

            Planta contratoPlanta = new Planta(rutPlanta,horas);

            float finalRecibir= contratoPlanta.calcularSueldo(t,b);

            System.out.println(nombre);
            System.out.println(rut);
            System.out.println("Años de servicio: "+annos);
            System.out.println("Sueldo base: "+sueldo);
            System.out.println("Bonificacion: "+t.calcularBonificacion());
            System.out.println("Beneficios: "+b.caclcularBenef());
            System.out.println("SUELDO FINAL: "+finalRecibir);


            sc.nextLine();
            System.out.println("Desea continuar? (s/n): ");
            continuar= sc.nextLine().toLowerCase();
            if (continuar.equals("n")){
                opcion=2;
            }
        }while(opcion==1);

    }
}
