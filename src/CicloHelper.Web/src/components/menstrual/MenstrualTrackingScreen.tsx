 import { MenstrualPeriodList } from "./MenstrualPeriodList";

 export function MenstrualTrackingScreen() {
   return (
     <div className="max-w-3xl mx-auto space-y-8">
       <div>
         <h1 className="text-2xl font-bold text-gray-900">Acompanhamento Menstrual</h1>
         <p className="text-gray-600 mt-1">
           Registre e acompanhe seu ciclo menstrual. Seus dados são privados e criptografados.
         </p>
       </div>

       <MenstrualPeriodList />
     </div>
   );
 }

 export default MenstrualTrackingScreen;
