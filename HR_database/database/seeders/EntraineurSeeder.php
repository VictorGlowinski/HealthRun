<?php

namespace Database\Seeders;

use Illuminate\Database\Console\Seeds\WithoutModelEvents;
use Illuminate\Database\Seeder;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;

class EntraineurSeeder extends Seeder
{
    /**
     * Run the database seeds.
     */    

    public function run(): void
    {
        //Ici on déclare un tableau de spécialités juste pour l'exemple
        $specialites = ['course a pied', 'sprint', 'musculation', 'fitness', 'yoga', 'pilates', 'crossfit'];
        DB::table('entraineurs')->insert([
            'ent_nom' => Str::random(10),//chaine de 10 caractères aléatoires pour le nom
            'ent_prenom' => Str::random(10), //chaine de 10 caractères aléatoires pour le prénom
            'ent_specialite' => $specialites[array_rand($specialites)], //spécialité aléatoire parmi celles du tableau
            'ent_mail' => Str::random(10) . '@gmail.com', //chaine de 10 caractères aléatoires + @gmail.com pour le mail
            'created_at' => now()->format('Y-m-d H:i:s'), //date et heure actuelles
            'updated_at' => now()->format('Y-m-d H:i:s'), //date et heure actuelles
        ]);
    }
}
