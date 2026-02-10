<?php

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

return new class extends Migration
{
    /**
     * Run the migrations.
     */

    public function up(): void
    {
        Schema::create('exercices', function (Blueprint $table) {
            $table->id('exe_id');
            $table->string('exe_intensite');
            $table->string('exe_date');
            $table->string('exe_description');
            $table->string('exe_duree');
            $table->unsignedBigInteger('exe_pla_id');
            $table->foreign('exe_pla_id')->references('pla_id')->on('plans');
            $table->unsignedBigInteger('exe_cat_id');
            $table->foreign('exe_cat_id')->references('cat_id')->on('categories');
            $table->timestamps();
        });
    }

    /**
     * Reverse the migrations.
     */
    public function down(): void
    {
        Schema::dropIfExists('exercices');
    }
};
