<?php

namespace Database\Seeders;

use Illuminate\Database\Console\Seeds\WithoutModelEvents;
use Illuminate\Database\Seeder;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;

class ClientSeeder extends Seeder
{
    /**
     * Run the database seeds.
     */

    public function run(): void
    {
        DB::table('clients')->insert([
            'cli_nom' => Str::random(10), //chaine de 10 caractères aléatoires pour le nom
            'cli_prenom' => Str::random(10),//chaine de 10 caractères aléatoires pour le prénom
            'cli_adresse' => Str::random(10),//chaine de 10 caractères aléatoires pour l'adresse
            'cli_tel' => Str::random(10), //chaine de 10 caractères aléatoires  pour le téléphone
            'cli_mail' => Str::random(10) . '@gmail.com', //chaine de 10 caractères aléatoires + @gmail.com pour le mail
            'cli_niveau_fitness' => Str::random(10), //chaine de 10 caractères aléatoires pour le niveau de fitness
            'cli_mot_de_passe' => Str::random(10), //chaine de 10 caractères aléatoires pour le mot de passe
            'created_at' => now()->format('Y-m-d H:i:s'), //date et heure actuelles
            'updated_at' => now()->format('Y-m-d H:i:s'), //date et heure actuelles
        ]);
    }
}
