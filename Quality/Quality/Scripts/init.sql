CREATE DATABASE IF NOT EXISTS quality_db
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;

USE quality_db;

SET NAMES utf8mb4;
SET FOREIGN_KEY_CHECKS = 0;

CREATE TABLE IF NOT EXISTS departments (
    id INT AUTO_INCREMENT PRIMARY KEY,
    name VARCHAR(120) NOT NULL UNIQUE,
    description TEXT,
    is_active TINYINT NOT NULL DEFAULT 1
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS users (
    id INT AUTO_INCREMENT PRIMARY KEY,
    username VARCHAR(50) NOT NULL UNIQUE,
    password VARCHAR(100) NOT NULL,
    full_name VARCHAR(180) NOT NULL,
    role ENUM('admin','doctor','quality_manager') NOT NULL,
    department_id INT NULL,
    phone VARCHAR(40),
    email VARCHAR(120),
    is_active TINYINT NOT NULL DEFAULT 1,
    CONSTRAINT fk_users_departments
        FOREIGN KEY (department_id) REFERENCES departments(id)
        ON DELETE SET NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS patients (
    id INT AUTO_INCREMENT PRIMARY KEY,
    card_number VARCHAR(30) NOT NULL UNIQUE,
    full_name VARCHAR(180) NOT NULL,
    birth_date DATE,
    gender VARCHAR(20),
    phone VARCHAR(40),
    email VARCHAR(120),
    policy_number VARCHAR(40),
    snils VARCHAR(20),
    passport VARCHAR(40),
    address VARCHAR(255),
    notes TEXT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS medical_services (
    id INT AUTO_INCREMENT PRIMARY KEY,
    name VARCHAR(180) NOT NULL,
    category VARCHAR(100),
    price DECIMAL(10,2) NOT NULL DEFAULT 0,
    duration_minutes INT NOT NULL DEFAULT 30,
    is_active TINYINT NOT NULL DEFAULT 1,
    description TEXT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS appointments (
    id INT AUTO_INCREMENT PRIMARY KEY,
    patient_id INT NOT NULL,
    doctor_id INT NOT NULL,
    department_id INT NOT NULL,
    appointment_date DATETIME NOT NULL,
    status ENUM('planned','completed','cancelled') NOT NULL DEFAULT 'planned',
    diagnosis TEXT,
    recommendations TEXT,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_appointments_patients
        FOREIGN KEY (patient_id) REFERENCES patients(id),
    CONSTRAINT fk_appointments_doctors
        FOREIGN KEY (doctor_id) REFERENCES users(id),
    CONSTRAINT fk_appointments_departments
        FOREIGN KEY (department_id) REFERENCES departments(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS appointment_services (
    id INT AUTO_INCREMENT PRIMARY KEY,
    appointment_id INT NOT NULL,
    service_id INT NOT NULL,
    price DECIMAL(10,2) NOT NULL,
    CONSTRAINT fk_appointment_services_appointments
        FOREIGN KEY (appointment_id) REFERENCES appointments(id)
        ON DELETE CASCADE,
    CONSTRAINT fk_appointment_services_services
        FOREIGN KEY (service_id) REFERENCES medical_services(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS patient_surveys (
    id INT AUTO_INCREMENT PRIMARY KEY,
    appointment_id INT NOT NULL UNIQUE,
    patient_id INT NOT NULL,
    doctor_id INT NOT NULL,
    department_id INT NOT NULL,
    service_quality_score INT NOT NULL,
    doctor_attention_score INT NOT NULL,
    waiting_time_score INT NOT NULL,
    cleanliness_score INT NOT NULL,
    comment TEXT,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_patient_surveys_appointments
        FOREIGN KEY (appointment_id) REFERENCES appointments(id),
    CONSTRAINT fk_patient_surveys_patients
        FOREIGN KEY (patient_id) REFERENCES patients(id),
    CONSTRAINT fk_patient_surveys_doctors
        FOREIGN KEY (doctor_id) REFERENCES users(id),
    CONSTRAINT fk_patient_surveys_departments
        FOREIGN KEY (department_id) REFERENCES departments(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS quality_indicators (
    id INT AUTO_INCREMENT PRIMARY KEY,
    name VARCHAR(160) NOT NULL,
    target_value DECIMAL(10,2),
    unit VARCHAR(40),
    description TEXT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS indicator_values (
    id INT AUTO_INCREMENT PRIMARY KEY,
    indicator_id INT NOT NULL,
    department_id INT NOT NULL,
    value DECIMAL(10,2) NOT NULL,
    period_date DATE NOT NULL,
    comment TEXT,
    CONSTRAINT fk_indicator_values_indicators
        FOREIGN KEY (indicator_id) REFERENCES quality_indicators(id),
    CONSTRAINT fk_indicator_values_departments
        FOREIGN KEY (department_id) REFERENCES departments(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS corrective_actions (
    id INT AUTO_INCREMENT PRIMARY KEY,
    title VARCHAR(180) NOT NULL,
    description TEXT,
    department_id INT NULL,
    responsible_user_id INT NULL,
    status ENUM('planned','in_progress','completed','overdue') NOT NULL DEFAULT 'planned',
    priority ENUM('low','medium','high') NOT NULL DEFAULT 'medium',
    deadline DATE,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    completed_at DATETIME NULL,
    result TEXT,
    CONSTRAINT fk_corrective_actions_departments
        FOREIGN KEY (department_id) REFERENCES departments(id)
        ON DELETE SET NULL,
    CONSTRAINT fk_corrective_actions_users
        FOREIGN KEY (responsible_user_id) REFERENCES users(id)
        ON DELETE SET NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS audit_log (
    id INT AUTO_INCREMENT PRIMARY KEY,
    user_id INT NULL,
    action VARCHAR(120),
    entity VARCHAR(120),
    details TEXT,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_audit_log_users
        FOREIGN KEY (user_id) REFERENCES users(id)
        ON DELETE SET NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

SET FOREIGN_KEY_CHECKS = 1;
