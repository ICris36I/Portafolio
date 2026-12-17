public class Planta extends Contrato{
    private float descuentoSalud;
    private float descuentoAFP;

    public Planta(){

    }

    public Planta(float descuentoSalud, float descuentoAFP) {
        this.descuentoSalud = descuentoSalud;
        this.descuentoAFP = descuentoAFP;
    }

    public Planta(String rutTrabajador, short horasTrabajadas, float sueldoFinal, float descuentoSalud, float descuentoAFP) {
        super(rutTrabajador, horasTrabajadas, sueldoFinal);
        this.descuentoSalud = descuentoSalud;
        this.descuentoAFP = descuentoAFP;
    }

   @Override
    public float calcularSueldo(Trabajador t, BeneficiosEmpresa b){
        float baseCalculada= super.calcularSueldo(t,b);
        this.descuentoAFP=baseCalculada*0.12f;
        this.descuentoSalud=baseCalculada*0.07f;
        this.sueldoFinal = baseCalculada -descuentoAFP -descuentoSalud;
        return this.sueldoFinal;
    }

}
