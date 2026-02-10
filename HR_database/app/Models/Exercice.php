<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Factories\HasFactory;
use Illuminate\Database\Eloquent\Model;

class Exercice extends Model
{
    use HasFactory;
    protected $primaryKey = 'exe_id'; // on définit le nom de la clé primaire
    protected $fillable = [ 'exe_intensite', 'exe_date', 'exe_description', 'exe_duree', 'exe_pla_id', 'exe_cat_id']; // on définit les colonnes de la table

    public static function getExercice($id){
        //cette méthode permet de récupérer un exercice par son id
        //on utilise self pour faire référence à la classe en cours
        return self::find($id);
    }
    public static function getExercices($keyword){
        //cette méthode permet de récupérer tous les exercices par rapport à un mot clé saisit par l'utilisateur
        //si le mot clé est vide, on retourne tous les exercices
        if (empty($keyword)) {
            return self::all();
        }

        //on utilise la méthode where pour chercher le mot clé dans les colonnes de la table
        //on utilise la méthode orWhere pour chercher le mot clé dans les colonnes de la table
        //on utilise la méthode select pour sélectionner les colonnes de la table
        //on utilise la méthode join pour joindre la table categories à la table exercices
        return self::join('categories', 'exercices.exe_cat_id', '=', 'categories.cat_id')
                ->where('exe_intensite', 'like', "%" . $keyword . "%")
                ->orWhere('exe_date', 'like', "%" . $keyword . "%")
                ->orWhere('exe_description', 'like', "%" . $keyword . "%")
                ->orWhere('exe_duree', 'like', "%" . $keyword . "%")
                ->orWhere('exe_pla_id', 'like', "%" . $keyword . "%")
                ->orWhere('categories.cat_nom', 'like', "%" . $keyword . "%")
                ->select('exercices.*', 'categories.cat_nom as categorie_nom')
                ->get();
    }
    public static function createExercice($data){
        //cette méthode permet de créer un exercice
        //les champs fournis dans le tableau $data sont insérés dans la table
        //on utilise self pour faire référence à la classe en cours
        //puis on utilise la méthode create pour insérer les données dans la table
        return self::create($data);
    }
    public static function updateExercice($id, $data){
        //cette méthode permet de mettre à jour un exercice
        //on utilise self pour faire référence à la classe en cours
        //puis on utilise la méthode find pour récupérer l'exercice par son id
        //puis on utilise la méthode update pour mettre à jour les données
        $exercice = self::find($id);
        if($exercice){
            $exercice->update($data);
            return $exercice;
        }
        return null;
    }
    public static function deleteExercice($id){
        //cette méthode permet de supprimer un exercice
        //on utilise self pour faire référence à la classe en cours
        //puis on utilise la méthode find pour récupérer l'exercice par son id
        //puis on utilise la méthode delete pour supprimer l'exercice
        $exercice = self::find($id);
        if($exercice){
            $exercice->delete();
            return true;
        }
        return false;
    }
    
}
